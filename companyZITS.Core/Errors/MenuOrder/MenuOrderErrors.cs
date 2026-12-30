using companyZITS.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace companyZITS.Core.Errors.MenuOrder;

public static class MenuOrderErrors
{
    public static Error NotFoundRow =>
    Error.NotFound("notFoundRow", "Order not found.");
    public static Error CheckRole =>
        Error.Forbidden("checkRole", "User is not allowed to place orders.");

    public static Error UserCartIsEmpty =>
        Error.Validation("userCartIsEmpty", "User cart is empty.");

    public static Error PhoneNumberHasNotVerified =>
        Error.Validation("phoneNumberHasNotVerified", "Phone number is not verified.");

    public static Error PhoneNumberIsRequired =>
        Error.Validation("phoneNumberIsRequired", "Phone number is required.");

    public static Error AddressIsRequired =>
        Error.Validation("addressIsRequired", "Address is required.");

    public static Error AddressNotFound =>
        Error.NotFound("addressNotFound", "User address not found.");

    public static Error OrderNotAllowed =>
        Error.Validation("orderNotAllowed", "Order is not allowed for selected menus or address.");

    public static Error ProductNotAvailable =>
        Error.Validation("productNotAvailable", "One or more products or additions are not available.");

    public static Error CarColorRequired =>
        Error.Validation("carColorRequired", "Car color is required.");

    public static Error CarTypeRequired =>
        Error.Validation("carTypeRequired", "Car type is required.");

    public static Error TableNumberRequired =>
        Error.Validation("tableNumberRequired", "Table number is required.");

    public static Error NoOrdersFound => Error.NotFound("noOrdersFound", "No orders found for this user.");
}
