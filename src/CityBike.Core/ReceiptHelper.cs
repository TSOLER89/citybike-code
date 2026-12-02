using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    public string Make(string? customerName, int seconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        string receipt = "";
        if (customerName != null)
        {
            if (customerName.Length > 0)
            {
                receipt = receipt + "Hej " + customerName + "!\n";
            }
            else
            {
                receipt = receipt + "Hej!\n";
            }
        }
        else
        {
            receipt = receipt + "Hej!\n";
        }
        receipt = receipt + "Kvitto för cykel " + bikeId + "\n";
        int minutes = seconds / 60;
        if (seconds % 60 != 0)
        {
            minutes = minutes + 1;
        }
        decimal price = 10 + minutes * 2.5m;
        if (price > 250)
        {
            price = 250;
        }
        receipt = receipt + "Tid: " + minutes + " påbörjade minuter\n";
        receipt = receipt + "Pris före rabatt: " + price.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        decimal discount = 0;
        if (customerType == 1)
        {
            discount = price * 0.1m;
        }
        else if (customerType == 2)
        {
            discount = price * 0.2m;
        }
        else if (customerType == 3)
        {
            discount = price * 0.5m;
        }
        if (discount > 0)
        {
            receipt = receipt + "Rabatt: " + discount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        }
        decimal finalPrice = price - discount;
        receipt = receipt + "Att betala: " + finalPrice.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        if (sendEmail)
        {
            if (email != null && email.Contains("@"))
            {
                receipt = receipt + "Skickas till " + email + "\n";
            }
            else
            {
                receipt = receipt + "Ingen giltig e-postadress, kvittot skickas inte\n";
            }
        }
        return receipt;
    }
}
