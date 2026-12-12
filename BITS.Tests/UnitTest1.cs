
using NUnit.Framework;
using BITS.EFCore.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BITS.Tests
{
    public class InventoryTests
    {
        [Test]
        public void CanRetrieveCurrentInventory()
        {
            using var context = new BitsContext();

            var inventory = context.Ingredients
                .AsNoTracking()
                .ToList();

            Assert.That(inventory, Is.Not.Null);
            Assert.That(inventory, Is.Not.Empty);
        }

        [Test]
        public void CanIdentifyLowStockIngredients()
        {
            using var context = new BitsContext();

            var lowStockItems = context.Ingredients
                .AsNoTracking()
                .Where(i => i.OnHandQuantity <= i.ReorderPoint)
                .ToList();

            Assert.That(
                lowStockItems.All(i =>
                    i.OnHandQuantity <= i.ReorderPoint),
                Is.True);
        }
    }
}
