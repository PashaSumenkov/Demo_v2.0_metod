private int calculateMaterialQuantity(int productTypeId, int materialTypeId,int requiredQuantity, int stockQuantity,double parameter1, double parameter2)
{
    try
    {
        var productType = db.Типы_продукции.FirstOrDefault(p => p.Номер_типа_продукции == productTypeId);
        var materialType = db.Типы_материалов.FirstOrDefault(m => m.Номер_типа_материала == materialTypeId);

        if (productType == null || materialType == null)
            return -1;

        int actualProductionQuantity = requiredQuantity - stockQuantity;
        if (actualProductionQuantity <= 0)
            return 0;

        double productCoefficient = productType.Коэффициент_типа_продукции ?? 1.0;
        double defectPercentage = materialType.Процент_брака_материала ?? 0.0;

        double materialPerUnit = parameter1 * parameter2 * productCoefficient;

        double totalMaterialWithoutDefect = materialPerUnit * actualProductionQuantity;

        double totalMaterialWithDefect = totalMaterialWithoutDefect / (1 - defectPercentage);

        return (int)Math.Ceiling(totalMaterialWithDefect);
    }
    catch (Exception)
    {
        return -1;
    }
}