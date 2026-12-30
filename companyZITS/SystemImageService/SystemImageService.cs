namespace companyZITS.Api.SystemImageServices
{
    using companyZITS.Api.Dtos;
    using companyZITS.Core;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    // ضيفي الـ namespace بتاع الـ Dtos والـ UnitOfWork هنا

    public class SystemImageService
    {
        private readonly IUnitOfWork _unitOfWork;

        private static readonly HashSet<string> StopWords = new()
    {
        "في", "من", "عن", "مع", "او", "هل", "لو", "ما", "لا", "علي", "الي", "ال",
        "of", "in", "to", "an", "and", "the", "for", "with"
    };

        public SystemImageService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<string> GetBestSystemImageForProductAsync(string productName)
        {
            string defaultPlaceholderUrl = "/SuggestImages/default image.png";
            int minRequiredScore = 20;

            var topMatch = await GetScoredSystemImagesAsync(productName, topCount: 1, allowTwoCharPrefix: true);

            if (topMatch.Any() && topMatch.First().Score >= minRequiredScore)
            {
                return topMatch.First().ImageUrl;
            }

            return defaultPlaceholderUrl;
        }

       public async Task<List<SuggestedImageDto>> GetScoredSystemImagesAsync(string searchText, int topCount = 10, bool allowTwoCharPrefix = false)
        {
            var allSystemImages = await _unitOfWork.SystemImages.GetAllAsync();
            if (string.IsNullOrWhiteSpace(searchText))
            {
                return allSystemImages
                    .Take(150)
                    .Select(img => new SuggestedImageDto
                    {
                        Id = img.Id,
                        ImageUrl = img.ImagePath,
                        NameAr = img.ItemName_ar,
                        NameEn = img.ItemName_en,
                        Score = 0
                    })
                    .ToList();
            }

            string fullNormalizedSearch = NormalizeArabic(searchText).Trim();
            var tokens = fullNormalizedSearch.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            bool IsStop(int i) =>
                StopWords.Contains(tokens[i]) && !(tokens[i] == "علي" && i > 0 && tokens[i - 1] == "ام");

            var keywords = tokens
                .Where((t, i) => t.Length >= 2 && !IsStop(i))
                .SelectMany(ExpandWord)
                .Distinct()
                .ToList();

            if (!keywords.Any())
                return new List<SuggestedImageDto>();


            int minPrefixLength = allowTwoCharPrefix ? 2 : 3;

            var globalValidWords = new HashSet<string>();
            foreach (var img in allSystemImages)
            {
                string allText = $"{NormalizeArabic(img.Keywords_ar ?? "")} {NormalizeArabic(img.KeyWords_en ?? "")} " +
                                 $"{NormalizeArabic(img.ItemName_ar ?? "")} {NormalizeArabic(img.ItemName_en ?? "")} " +
                                 $"{NormalizeArabic(img.ItemCategoryName_ar ?? "")} {NormalizeArabic(img.ItemCategoryName_en ?? "")}";

                var words = allText.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    globalValidWords.Add(word);
                }
            }

            var scoredList = new List<SuggestedImageDto>();


            foreach (var img in allSystemImages)
            {
                int currentImageScore = 0;

                string imgNameAr = NormalizeArabic(img.ItemName_ar ?? "").Trim();
                string imgNameEn = NormalizeArabic(img.ItemName_en ?? "").Trim();
                string imgCategoryAr = NormalizeArabic(img.ItemCategoryName_ar ?? "").Trim();
                string imgCategoryEn = NormalizeArabic(img.ItemCategoryName_en ?? "").Trim();
                string imgKeywordsAr = NormalizeArabic(img.Keywords_ar ?? "");
                string imgKeywordsEn = NormalizeArabic(img.KeyWords_en ?? "");


                if (imgNameAr == fullNormalizedSearch || imgNameEn == fullNormalizedSearch)
                {
                    currentImageScore += 100;
                }

                else if (imgCategoryAr == fullNormalizedSearch || imgCategoryEn == fullNormalizedSearch)
                {
                    currentImageScore += 50;
                }


                var nameWords = $"{imgNameAr} {imgNameEn}"
                    .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToHashSet();

                var otherWords = $"{imgKeywordsAr} {imgKeywordsEn} {imgCategoryAr} {imgCategoryEn}"
                    .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .ToHashSet();

                var allDbWords = nameWords.Union(otherWords).ToHashSet();


                foreach (var keyword in keywords)
                {
                    if (nameWords.Contains(keyword))
                    {
                        currentImageScore += 20;
                    }
                    else if (otherWords.Contains(keyword))
                    {
                        currentImageScore += 10;
                    }
                    else if (globalValidWords.Contains(keyword))
                    {
                        continue;
                    }
                    else if (keyword.Length >= minPrefixLength && nameWords.Any(w => w.StartsWith(keyword)))
                    {
                        currentImageScore += 9;
                    }
                    else if (keyword.Length >= minPrefixLength && otherWords.Any(w => w.StartsWith(keyword)))
                    {
                        currentImageScore += 7;
                    }
                    else if (keyword.Length >= 4)
                    {
                        foreach (var dbWord in allDbWords)
                        {
                            if (keyword[0] != dbWord[0]) continue;

                            int errorCount = GetSpellingErrorCount(keyword, dbWord);

                            if ((keyword.Length <= 5 && errorCount == 1) || (keyword.Length > 5 && errorCount <= 2))
                            {
                                currentImageScore += 5;
                                break;
                            }
                        }
                    }
                }

                if (currentImageScore > 0)
                {
                    scoredList.Add(new SuggestedImageDto
                    {
                        Id = img.Id,
                        ImageUrl = img.ImagePath,
                        NameAr = img.ItemName_ar,
                        NameEn = img.ItemName_en,
                        Score = currentImageScore
                    });
                }
            }
            return scoredList.OrderByDescending(x => x.Score)
                             .ThenByDescending(x => x.Id)
                             .Take(topCount)
                             .ToList();
        }

        private IEnumerable<string> ExpandWord(string word)
        {
            yield return word;

            if (word.StartsWith("ال") && word.Length >= 5)
            {
                yield return word.Substring(2);
            }
        }

        private string NormalizeArabic(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            return text.ToLowerInvariant().Replace("أ", "ا")
                       .Replace("إ", "ا")
                       .Replace("آ", "ا")
                       .Replace("ة", "ه")
                       .Replace("ى", "ي")
                       .Replace("ث", "ت")
                       .Replace("ذ", "ز")
                       .Replace("ظ", "ز")
                       .Trim();
        }
        private int GetSpellingErrorCount(string source, string target)
        {
            if (string.IsNullOrEmpty(source)) return string.IsNullOrEmpty(target) ? 0 : target.Length;
            if (string.IsNullOrEmpty(target)) return source.Length;

            int[,] distance = new int[source.Length + 1, target.Length + 1];

            for (int i = 0; i <= source.Length; distance[i, 0] = i++) ;
            for (int j = 0; j <= target.Length; distance[0, j] = j++) ;

            for (int i = 1; i <= source.Length; i++)
            {
                for (int j = 1; j <= target.Length; j++)
                {
                    int cost = (target[j - 1] == source[i - 1]) ? 0 : 1;
                    distance[i, j] = Math.Min(
                        Math.Min(distance[i - 1, j] + 1, distance[i, j - 1] + 1),
                        distance[i - 1, j - 1] + cost);
                }
            }
            return distance[source.Length, target.Length];
        }
    }
}
