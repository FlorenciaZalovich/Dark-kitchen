using DarkKitchen.Domain.Entities;
namespace DarkKitchen.Domain.Test;

[TestClass]
public class OrderTest
{
    private static DeliveryType GetValidDeliveryType() => new()
    {
        Id = 1,
        Name = "Express",
        Cost = 150
    };

    private static OrderProduct GetValidOrderProduct() => new()
    {
        Product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"],
            Price = 250
        },
        Quantity = 2
    };

    private static Address GetValidAddress() => new()
    {
        Street = "Av. Italia",
        DoorNumber = "1234",
        Apartment = "301"
    };

    [TestMethod]
    public void Order_WithNoProducts_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = []
        });
    }

    [TestMethod]
    public void Order_WithNullProducts_ShouldThrowException()
    {
        Assert.ThrowsException<ArgumentException>(() => new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = null
        });
    }

    [TestMethod]
    public void Order_WhenCreated_ShouldBeInPendingStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        Assert.AreEqual(OrderStatus.Pending, order.Status);
    }

    [TestMethod]
    public void Order_ShouldCalculateSubtotalCorrectly()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        Assert.AreEqual(500, order.Subtotal);
    }

    [TestMethod]
    public void Order_ShouldCalculateTotalWithShippingAndIVA()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        Assert.AreEqual(760, order.Total);
    }

    [TestMethod]
    public void Order_WhenPrepared_ShouldChangeToPreparedStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Prepare();
        Assert.AreEqual(OrderStatus.Prepared, order.Status);
    }

    [TestMethod]
    public void Order_WhenNotPending_ShouldThrowExceptionOnPrepare()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Prepare();
        Assert.ThrowsException<InvalidOperationException>(order.Prepare);
    }

    [TestMethod]
    public void Order_WhenCancelled_ShouldChangeToCancelledStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Cancel();
        Assert.AreEqual(OrderStatus.Cancelled, order.Status);
    }

    [TestMethod]
    public void Order_WhenNotPending_ShouldThrowExceptionOnCancel()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Cancel();
        Assert.ThrowsException<InvalidOperationException>(order.Cancel);
    }

    [TestMethod]
    public void Order_WhenOnTheWay_ShouldChangeToOnTheWayStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Prepare();
        order.SendOnTheWay();
        Assert.AreEqual(OrderStatus.OnTheWay, order.Status);
    }

    [TestMethod]
    public void Order_WhenDelivered_ShouldChangeToDeliveredStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Prepare();
        order.SendOnTheWay();
        order.Deliver();
        Assert.AreEqual(OrderStatus.Delivered, order.Status);
    }

    [TestMethod]
    public void Order_WhenNotDelivered_ShouldChangeToNotDeliveredStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Prepare();
        order.SendOnTheWay();
        order.NotDeliver();
        Assert.AreEqual(OrderStatus.NotDelivered, order.Status);
    }

    [TestMethod]
    public void Order_WhenCreated_ShouldHaveCurrentDate()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        Assert.AreEqual(DateTime.Today, order.Date.Date);
    }

    [TestMethod]
    public void Order_WhenCreated_ShouldHaveOrderNumberDefaultZero()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        Assert.AreEqual(0, order.OrderNumber);
    }

    [TestMethod]
    public void Order_WithPromotion_ShouldApplyDiscountBeforeIVA()
    {
        var product = new Product
        {
            Code = "PROD1",
            Name = "Hamburguesa clasica",
            Description = "Hamburguesa con queso cheddar y papas fritas",
            CommercialLine = CommercialLine.ComboBurgers,
            Category = Category.Fritos,
            Photos = ["foto1.jpg"],
            Price = 250
        };

        var promotion = new Promotion
        {
            Name = "Black Friday",
            DateFrom = new DateTime(2026, 1, 25),
            DateTo = new DateTime(2026, 1, 30),
            DiscountPercentage = 10,
            Products = [product]
        };

        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [new OrderProduct { Product = product, Quantity = 2 }],
            Promotions = [promotion]
        };

        Assert.AreEqual(699, order.Total);
    }

    [TestMethod]
    public void Order_WhenPrepared_ShouldUpdateStatusTimestamp()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        var before = DateTime.Now;
        order.Prepare();
        Assert.IsTrue(order.StatusUpdatedAt >= before);
    }

    [TestMethod]
    public void Order_WhenDelayed_ShouldChangeToDelayedStatus()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };

        order.Delay();

        Assert.AreEqual(OrderStatus.Delayed, order.Status);
    }

    [TestMethod]
    public void Order_WhenNotPending_ShouldThrowExceptionOnDelay()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Prepare();

        Assert.ThrowsException<InvalidOperationException>(order.Delay);
    }

    [TestMethod]
    public void Order_WhenDelayed_ShouldBePreparable()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Delay();

        order.Prepare();

        Assert.AreEqual(OrderStatus.Prepared, order.Status);
    }

    [TestMethod]
    public void Order_WhenDelayed_ShouldUpdateStatusTimestamp()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        var before = DateTime.Now;

        order.Delay();

        Assert.IsTrue(order.StatusUpdatedAt >= before);
    }

    [TestMethod]
    public void Order_WhenDelayed_ShouldBeCancellable()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Delay();

        order.Cancel();

        Assert.AreEqual(OrderStatus.Cancelled, order.Status);
    }

    [TestMethod]
    public void Order_WhenDelayed_Cancel_ShouldUpdateStatusTimestamp()
    {
        var order = new Order
        {
            ClientId = 1,
            DeliveryType = GetValidDeliveryType(),
            Address = GetValidAddress(),
            Products = [GetValidOrderProduct()]
        };
        order.Delay();
        var before = DateTime.Now;

        order.Cancel();

        Assert.IsTrue(order.StatusUpdatedAt >= before);
    }
}
