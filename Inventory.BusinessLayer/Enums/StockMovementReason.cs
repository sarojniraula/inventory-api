namespace Inventory.BusinessLayer.Enums;

public enum StockMovementReason
{
    InitialStock = 100,
    SupplierDelivery = 200,
    DirectSale = 300,
    DamagedProduct = 400,
    CustomerReturn = 500,
    StockCorrectionIncrease = 600,
    StockCorrectionDecrease = 601,
    TransferIn = 700,
    TransferOut = 800,
    ReservationConfirmed = 900
}