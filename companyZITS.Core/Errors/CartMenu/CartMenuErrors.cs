using companyZITS.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Errors.CartMenu;

public static class CartMenuErrors
{

    public static Error DuplicateItemsNotAllowed =>
        Error.Validation("duplicateItemsNotAllowed", "Duplicate items with the same configuration are not allowed.");

    public static Error NoValidProductIds =>
        Error.Validation("noValidProductIds", "No valid product IDs provided.");

    public static Error SerialIsNotCorrect =>
        Error.Validation("serialIsNotCorrect", "Menu serial is not correct.");

    public static Error ProductNotAvailable(int productId) =>
        Error.Validation("productNotAvailable", $"Product {productId} is not available.");

    public static Error ProductPriceNotFound =>
        Error.Validation("productPriceNotFound", "Product price not found.");

    public static Error InvalidAddition(int additionId, int parentProductId) =>
        Error.Validation("invalidAddition", $"Addition {additionId} does not belong to product {parentProductId}.");
    public static Error NoCartItemsToDelete =>
    Error.Validation("noCartItemsToDelete", "No cart items found to delete.");
}
