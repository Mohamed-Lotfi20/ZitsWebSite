using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace companyZITS.EF.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text.Json;
    using System.Text.RegularExpressions;

    public static class ImageHelper
    {
        private const string DefaultImagesFolder = "wwwroot/UploadedFiles/DefaultImages";
        private const string SynonymsFile = "wwwroot/UploadedFiles/Synonyms.json";

        // caches
        private static Dictionary<string, List<string>> _synonymsCache;
        private static readonly object _cacheLock = new();
        private static Dictionary<string, string> _normalizedFileToFullPath; // normalizedName -> fullPath
        private static DateTime _imagesCacheTimestamp = DateTime.MinValue;
        private static TimeSpan _imagesCacheTtl = TimeSpan.FromMinutes(10); // يمكن تعديلها

        // استثناءات معروفة لتجنب تطابقات زائفة (sensitive/ambiguous pairs)
        private static readonly List<(string, string)> _exclusionPairs = new()
    {
        ("كفتة", "فتة"),
        ("فتة", "كفتة"),
        ("شوربة", "شاورما"),
        ("روز", "رز"),
        ("رز", "روز"),
        ("كريب", "كرب")
    };

        // كلمات نوع/فئة شائعة (تستخدم للتصنيف الأولي) - نوسعها تدريجياً
        private static readonly string[] _typeWords = new[] {
        "كريب","كريبات","بيتزا","ساندويتش","سندوتش","فطار","عشاء","غداء","مشويات","طاجن","شوربه","شوربة","سلطه","سلطة",
        "شاورما","برجر","مكرونة","محشى","فتة","فتات","وجبة","وجبات","صواني","صينية","سلطات","مشروبات","مشروب","مشروبات"
    };

        // كلمات مكونات/بروتينات مهمة (تزيد الوزن لأن لها تأثير كبير)
        private static readonly string[] _ingredientHints = new[] {
        "سجق","سوسيس","نقانق","دجاج","فراخ","لحم","كفتة","جبن","مشروم","روبيان","جمبري","سمك","روبيانى","موزة","بشاميل"
    };

        // كلمات عامة نخفض وزنها
        private static readonly string[] _weakWords = new[] {
        "وجبة","طبق","صحن","حجم","صغير","كبير","سادة","ساده","ميني","عائلي","كومبو","ميجا","دبل","كلاسيك","سوبر"
    };

        // كلمات سيادية (لو وجدت يجب إعطاؤها أولوية قوية) مثل "فتة","طاجن","صينية"
        private static readonly string[] _dominantDishWords = new[] { "فتة", "طاجن", "صينية", "صواني", "محشي" };

        // ==== Public API (interface unchanged) ====
        public static string GetDefaultImageForProduct(string productName, string? categoryName = null, int? categoryId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(productName)) return null;

                EnsureImagesCache();

                var normalizedProduct = Normalize(productName);
                var normalizedCategory = string.IsNullOrWhiteSpace(categoryName) ? null : Normalize(categoryName);
                var synonyms = LoadSynonyms();

                // 0. exact file match (filename == product)
                if (_normalizedFileToFullPath.TryGetValue(normalizedProduct, out var exactPath))
                    return BuildRelativePath(exactPath);

                // 0.b exact match ignoring definite article "ال" on product or category
                var productNoDef = StripDefiniteArticle(normalizedProduct);
                if (productNoDef != normalizedProduct && _normalizedFileToFullPath.TryGetValue(productNoDef, out var exactNoDef))
                    return BuildRelativePath(exactNoDef);

                // 1. combined product + category exact (product + " " + category) or category + product
                if (!string.IsNullOrWhiteSpace(normalizedCategory))
                {
                    var combined1 = Normalize($"{productName} {categoryName}");
                    var combined2 = Normalize($"{categoryName} {productName}");

                    if (_normalizedFileToFullPath.TryGetValue(combined1, out var comb1)) return BuildRelativePath(comb1);
                    if (_normalizedFileToFullPath.TryGetValue(combined2, out var comb2)) return BuildRelativePath(comb2);

                    // also try with removed definite article
                    var comb1NoDef = StripDefiniteArticle(combined1);
                    if (comb1NoDef != combined1 && _normalizedFileToFullPath.TryGetValue(comb1NoDef, out var comb1n)) return BuildRelativePath(comb1n);
                }

                // 2. category-id filename convention (e.g., "123_name.ext")
                if (categoryId.HasValue)
                {
                    var pref = categoryId.Value.ToString() + "_";
                    var catMatch = _normalizedFileToFullPath
                        .Where(kv => Path.GetFileName(kv.Value).StartsWith(pref, StringComparison.OrdinalIgnoreCase))
                        .Select(kv => kv.Value)
                        .FirstOrDefault();
                    if (catMatch != null) return BuildRelativePath(catMatch);
                }

                // 3. strong synonyms direct match (product contains a synonym key)
                var productTokens = TokenizeWords(normalizedProduct).ToList();
                foreach (var kv in synonyms)
                {
                    var keyNorm = Normalize(kv.Key);
                    if (!normalizedProduct.Contains(keyNorm)) continue;
                    foreach (var v in kv.Value)
                    {
                        var vNorm = Normalize(v);
                        var match = _normalizedFileToFullPath.Keys.FirstOrDefault(fn => fn.Contains(vNorm));
                        if (match != null) return BuildRelativePath(_normalizedFileToFullPath[match]);
                    }
                }

                // 4. if product contains a dominant dish word (فتة/طاجن/صينية...) -> search for files starting with that dominant word
                var dom = _dominantDishWords.FirstOrDefault(d => normalizedProduct.Contains(d));
                if (dom != null)
                {
                    // try exact dish + remaining phrase
                    var afterDominant = TrimWordPrefix(normalizedProduct, dom).Trim();
                    if (!string.IsNullOrWhiteSpace(afterDominant))
                    {
                        var candidateName = Normalize($"{dom} {afterDominant}");
                        var cand = _normalizedFileToFullPath.Keys.FirstOrDefault(k => k.StartsWith(candidateName));
                        if (cand != null) return BuildRelativePath(_normalizedFileToFullPath[cand]);
                    }

                    // fallback to any image that starts with the dominant word
                    var domAny = _normalizedFileToFullPath.Keys.FirstOrDefault(k => k.StartsWith(dom));
                    if (domAny != null) return BuildRelativePath(_normalizedFileToFullPath[domAny]);
                }

                // 5. strong partial matches: prefer images that contain ALL important tokens (excluding weak words)
                var importantProductWords = productTokens.Where(w => !_weakWords.Contains(w) && w.Length > 1).ToArray();
                if (importantProductWords.Length > 0)
                {
                    // match candidates that contain all important tokens as whole words (avoid substring-in-word pitfalls)
                    var allMatches = _normalizedFileToFullPath.Keys
                        .Select(fn => new { Fn = fn, Count = importantProductWords.Count(w => WordExistsSeparately(fn, w)) })
                        .OrderByDescending(x => x.Count)
                        .ToList();

                    var top = allMatches.FirstOrDefault();
                    if (top != null && top.Count == importantProductWords.Length)
                        return BuildRelativePath(_normalizedFileToFullPath[top.Fn]);
                }

                // 6. Type-forward search: if categoryName is meaningful and looks like a type (pizza, shawarma, etc.) prefer images containing that
                if (!string.IsNullOrWhiteSpace(normalizedCategory) && IsCategoryMeaningful(normalizedCategory))
                {
                    // Exact category image (short/simple) preferred
                    var catSimple = _normalizedFileToFullPath.Keys.FirstOrDefault(k => k == normalizedCategory || k == StripDefiniteArticle(normalizedCategory));
                    if (catSimple != null) return BuildRelativePath(_normalizedFileToFullPath[catSimple]);

                    // images that contain the category name but also some token from product (category + token)
                    var catCombined = _normalizedFileToFullPath.Keys
                        .Select(k => new { Key = k, Score = CalculateAdvancedWeightedScore(normalizedProduct, k, synonyms) })
                        .OrderByDescending(x => x.Score)
                        .FirstOrDefault(x => x.Score >= 0.40 && x.Key.Contains(normalizedCategory));
                    if (catCombined != null) return BuildRelativePath(_normalizedFileToFullPath[catCombined.Key]);
                }

                // 7. Weighted similarity across candidates (global)
                var scored = _normalizedFileToFullPath.Keys
                    .Select(fn => new { Fn = fn, Score = CalculateAdvancedWeightedScore(normalizedProduct, fn, synonyms) })
                    .OrderByDescending(x => x.Score)
                    .ToList();

                var best = scored.FirstOrDefault();
                if (best != null && best.Score >= 0.65) // stricter high-confidence threshold
                    return BuildRelativePath(_normalizedFileToFullPath[best.Fn]);

                // 8. allow category-limited lower threshold
                if (!string.IsNullOrWhiteSpace(normalizedCategory))
                {
                    var inCategory = scored.Where(x => x.Fn.Contains(normalizedCategory)).OrderByDescending(x => x.Score).FirstOrDefault();
                    if (inCategory != null && inCategory.Score >= 0.45)
                        return BuildRelativePath(_normalizedFileToFullPath[inCategory.Fn]);
                }

                // 9. last resort: fuzzy single-word containment (low threshold), but avoid substring-in-word matches that are in exclusion pairs
                var fallback = _normalizedFileToFullPath.Keys
                    .Select(fn => new
                    {
                        Fn = fn,
                        Score = productTokens.Max(pw => CalculateSimilarity(pw, fn))
                    })
                    .OrderByDescending(x => x.Score)
                    .FirstOrDefault();

                if (fallback != null && fallback.Score > 0.50)
                {
                    // protect from selecting image from different category when product indicates category explicitly
                    if (!string.IsNullOrWhiteSpace(normalizedCategory))
                    {
                        if (fallback.Fn.Contains(normalizedCategory)) // safe
                            return BuildRelativePath(_normalizedFileToFullPath[fallback.Fn]);

                        // otherwise prefer to return category image if exists
                        var catAny = _normalizedFileToFullPath.Keys.FirstOrDefault(k => k.Contains(normalizedCategory));
                        if (catAny != null) return BuildRelativePath(_normalizedFileToFullPath[catAny]);
                    }
                    else
                    {
                        return BuildRelativePath(_normalizedFileToFullPath[fallback.Fn]);
                    }
                }

                // 10. fallback: return category image if there is a meaningful category image
                if (!string.IsNullOrWhiteSpace(normalizedCategory) && IsCategoryMeaningful(normalizedCategory))
                {
                    var catImage = _normalizedFileToFullPath.Keys.FirstOrDefault(k => k == normalizedCategory || k == StripDefiniteArticle(normalizedCategory));
                    if (catImage != null) return BuildRelativePath(_normalizedFileToFullPath[catImage]);

                    // try any that contains category name
                    var anyCat = _normalizedFileToFullPath.Keys.FirstOrDefault(k => k.Contains(normalizedCategory));
                    if (anyCat != null) return BuildRelativePath(_normalizedFileToFullPath[anyCat]);
                }

                // 11. nothing safe found
                return null;
            }
            catch
            {
                return null;
            }
        }

        // ========== Helper & Scoring functions ==========

        // ensure _normalizedFileToFullPath is populated and refreshed periodically
        private static void EnsureImagesCache()
        {
            lock (_cacheLock)
            {
                if (_normalizedFileToFullPath != null && (DateTime.Now - _imagesCacheTimestamp) < _imagesCacheTtl) return;

                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), DefaultImagesFolder);
                var dic = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                if (Directory.Exists(folderPath))
                {
                    var allFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories)
                        .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                                 || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                                 || f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase));

                    foreach (var f in allFiles)
                    {
                        var name = Path.GetFileNameWithoutExtension(f);
                        var normName = Normalize(name);

                        // add normalized filename key
                        if (!dic.ContainsKey(normName)) dic[normName] = f;

                        // if file is under a subfolder, include folder-based keys to prefer folder-context matches
                        var rel = GetRelativeAfterDefaultImages(f);
                        if (!string.IsNullOrEmpty(rel))
                        {
                            // rel like "كريبات/كريب فراخ.png" -> split
                            var parts = rel.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                            if (parts.Length >= 2)
                            {
                                var folder = Normalize(parts[0]);
                                var fileOnly = Normalize(Path.GetFileNameWithoutExtension(parts[1]));

                                // key: folder/filename
                                var folderFileKey = Normalize(folder + " " + fileOnly);
                                if (!dic.ContainsKey(folderFileKey)) dic[folderFileKey] = f;

                                // key: filename folder (other order)
                                var fileFolderKey = Normalize(fileOnly + " " + folder);
                                if (!dic.ContainsKey(fileFolderKey)) dic[fileFolderKey] = f;

                                // also register folder alone (as a possible category image)
                                if (!dic.ContainsKey(folder)) dic[folder] = f;
                            }

                            // if path is deeper (subfolders more than 1), generate joined key
                            if (parts.Length > 2)
                            {
                                var joined = Normalize(string.Join(" ", parts.Take(parts.Length - 1).Select(p => Path.GetFileName(p))));
                                var fileOnly = Normalize(Path.GetFileNameWithoutExtension(parts.Last()));
                                var joinedKey = Normalize(joined + " " + fileOnly);
                                if (!dic.ContainsKey(joinedKey)) dic[joinedKey] = f;
                            }
                        }

                        // if filename contains common separators to indicate english name or alternate names,
                        // e.g. "كريب فراخ - Chicken Crepe", register both parts
                        var splits = Regex.Split(name, @"\s*[-|/\\]\s*").Where(s => !string.IsNullOrWhiteSpace(s)).ToArray();
                        if (splits.Length >= 2)
                        {
                            foreach (var s in splits)
                            {
                                var k = Normalize(s);
                                if (!dic.ContainsKey(k)) dic[k] = f;
                            }

                            // combined normalized variants
                            var combined = Normalize(string.Join(" ", splits));
                            if (!dic.ContainsKey(combined)) dic[combined] = f;
                        }
                    }
                }
                _normalizedFileToFullPath = dic;
                _imagesCacheTimestamp = DateTime.Now;
            }
        }

        // advanced weighted scoring (improved safeguards)
        private static double CalculateAdvancedWeightedScore(string productNorm, string imgNameNorm, Dictionary<string, List<string>> synonyms)
        {
            var pWords = TokenizeWords(productNorm).ToList();
            var iWords = TokenizeWords(imgNameNorm).ToList();

            // protect against empty
            if (!pWords.Any() || !iWords.Any()) return 0;

            double totalWeight = 0;
            double weightedSum = 0;

            foreach (var pw in pWords)
            {
                if (string.IsNullOrWhiteSpace(pw) || pw.Length < 2) continue;

                // avoid substring-in-word errors: if pw is part of a known exclusion pair, handle separately
                if (_exclusionPairs.Any(ep => pw == ep.Item1 || pw == ep.Item2))
                {
                    // we still allow matching only when img word matches whole token
                }

                double wordWeight = 1.0;
                if (_ingredientHints.Any(h => pw == h || pw.Contains(h) || h.Contains(pw))) wordWeight = 2.4;
                else if (_typeWords.Any(t => pw == t || pw.Contains(t) || t.Contains(pw))) wordWeight = 1.4;
                else if (_weakWords.Any(w => pw == w || w.Contains(pw) || pw.Contains(w))) wordWeight = 0.4;

                double bestLocal = 0.0;
                foreach (var iw in iWords)
                {
                    // skip matches that are actually dangerous exclusion pairs like "كفتة" vs "فتة"
                    if (_exclusionPairs.Any(p => (pw == p.Item1 && iw.Contains(p.Item2)) || (pw == p.Item2 && iw.Contains(p.Item1))))
                        continue;

                    // require word boundary presence for strong matches
                    double s = CalculateSimilarity(pw, iw);

                    // synonyms boost
                    if (IsSynonym(pw, iw, synonyms)) s = Math.Max(s, 0.90);

                    // whole-word containment boost
                    if (WordExistsSeparately(imgNameNorm, pw) || WordExistsSeparately(productNorm, iw))
                    {
                        s = Math.Max(s, s + 0.15);
                    }

                    if (s > bestLocal) bestLocal = s;
                }

                if (bestLocal > 0)
                    weightedSum += bestLocal * wordWeight;

                totalWeight += wordWeight;
            }

            if (totalWeight == 0) return 0;
            double baseScore = weightedSum / totalWeight;

            // product-level boosting: if image name contains multiple ingredient hints found in product, boost more
            var productIngredientMatches = _ingredientHints.Count(h => productNormContains(productNorm, h) && imgNameNorm.Contains(h));
            if (productIngredientMatches > 0) baseScore = Math.Min(1.0, baseScore + 0.05 * productIngredientMatches);

            // penalty: if the match relies on a single tiny token only, reduce confidence
            var matchedTokens = TokenizeWords(imgNameNorm).Count(iw => pWords.Any(pw => CalculateSimilarity(pw, iw) > 0.6));
            if (matchedTokens <= 1) baseScore *= 0.85;

            return baseScore;
        }

        private static bool productNormContains(string productNorm, string fragment)
            => !string.IsNullOrWhiteSpace(productNorm) && productNorm.Contains(Normalize(fragment));

        // tokenize by spaces (after normalize) but keep tokens whole
        private static string[] TokenizeWords(string normalized)
        {
            if (string.IsNullOrWhiteSpace(normalized)) return Array.Empty<string>();
            return normalized.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        }

        // detect whole-word existence in normalized string (avoids substring-in-word like "فتة" in "كفتة")
        private static bool WordExistsSeparately(string normalized, string token)
        {
            if (string.IsNullOrWhiteSpace(normalized) || string.IsNullOrWhiteSpace(token)) return false;
            var pattern = $@"(?<=^|\s){Regex.Escape(token)}(?=\s|$)";
            return Regex.IsMatch(normalized, pattern);
        }

        // synonyms lookup (cached)
        private static Dictionary<string, List<string>> LoadSynonyms()
        {
            if (_synonymsCache != null) return _synonymsCache;
            lock (_cacheLock)
            {
                if (_synonymsCache != null) return _synonymsCache;
                try
                {
                    var path = Path.Combine(Directory.GetCurrentDirectory(), SynonymsFile);
                    if (!File.Exists(path)) { _synonymsCache = new(); return _synonymsCache; }
                    var json = File.ReadAllText(path);
                    _synonymsCache = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json)
                                     ?? new Dictionary<string, List<string>>();
                }
                catch
                {
                    _synonymsCache = new Dictionary<string, List<string>>();
                }
                return _synonymsCache;
            }
        }

        private static bool IsSynonym(string w1, string w2, Dictionary<string, List<string>> synonyms)
        {
            if (string.IsNullOrWhiteSpace(w1) || string.IsNullOrWhiteSpace(w2)) return false;
            foreach (var kv in synonyms)
            {
                var key = Normalize(kv.Key);
                var vals = kv.Value.Select(Normalize).ToList();
                if (key == w1 && vals.Contains(w2)) return true;
                if (key == w2 && vals.Contains(w1)) return true;
                if (vals.Contains(w1) && vals.Contains(w2)) return true;
            }
            return false;
        }

        // Levenshtein-based similarity (0..1)
        private static double CalculateSimilarity(string s1, string s2)
        {
            if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0;
            int n = s1.Length, m = s2.Length;
            var d = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) d[i, 0] = i;
            for (int j = 0; j <= m; j++) d[0, j] = j;
            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= m; j++)
                {
                    int cost = s1[i - 1] == s2[j - 1] ? 0 : 1;
                    d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + cost);
                }
            int max = Math.Max(n, m);
            return max == 0 ? 0 : 1.0 - (double)d[n, m] / max;
        }

        // normalize: remove punctuation, unify arabic letters, remove diacritics (best-effort)
        private static string Normalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;
            text = text.Trim().ToLowerInvariant();
            // unify basic Arabic letters
            text = text.Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ؤ", "و").Replace("ئ", "ي").Replace("ة", "ه");

            // remove common punctuation/symbols but keep spaces and letters/numbers and slash
            text = new string(text.Where(c => char.IsLetterOrDigit(c) || char.IsWhiteSpace(c) || c == '/').ToArray());

            // normalize multiple spaces
            while (text.Contains("  ")) text = text.Replace("  ", " ");

            // trim leading/trailing spaces
            return text.Trim();
        }

        private static string StripDefiniteArticle(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;
            // remove leading "ال" from words at start or after space
            var tokens = TokenizeWords(text).ToList();
            for (int i = 0; i < tokens.Count; i++)
            {
                if (tokens[i].StartsWith("ال") && tokens[i].Length > 2)
                    tokens[i] = tokens[i].Substring(2);
            }
            return string.Join(' ', tokens);
        }

        private static string TrimWordPrefix(string text, string prefix)
        {
            if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(prefix)) return text;
            var idx = text.IndexOf(prefix, StringComparison.Ordinal);
            if (idx < 0) return text;
            return text.Remove(idx, prefix.Length).Trim();
        }

        private static bool IsCategoryMeaningful(string normalizedCategory)
        {
            if (string.IsNullOrWhiteSpace(normalizedCategory)) return false;
            // if category is one of known type words, it's meaningful
            if (_typeWords.Any(t => normalizedCategory.Contains(t) || t.Contains(normalizedCategory))) return true;

            // avoid categories like "رمضانيات" or "عروض" - heuristic: if category contains these tokens consider not meaningful
            var noisy = new[] { "رمض", "عرض", "شعبي", "يومي", "خاص", "مناسبات" };
            if (noisy.Any(n => normalizedCategory.Contains(n))) return false;

            // otherwise consider it meaningful (conservative)
            return true;
        }

        private static string BuildRelativePath(string fullPath)
        {
            var index = fullPath.IndexOf("DefaultImages", StringComparison.OrdinalIgnoreCase);
            if (index == -1)
                return null;

            var relativePart = fullPath.Substring(index).Replace("\\", "/");
            return "/" + relativePart;
        }

        // helper: get substring after "DefaultImages" (relative path with folders)
        private static string GetRelativeAfterDefaultImages(string fullPath)
        {
            var index = fullPath.IndexOf("DefaultImages", StringComparison.OrdinalIgnoreCase);
            if (index == -1) return null;
            var rel = fullPath.Substring(index + "DefaultImages".Length).TrimStart('\\', '/');
            return rel;
        }
    }

}
