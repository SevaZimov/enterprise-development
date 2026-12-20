using CarWash.Domain;

namespace CarWash.Client.Shared;

internal static class CategoryNames
{
    public static string Display(VehicleCategory category)
    {
        return category switch
        {
            VehicleCategory.Car => "Легковой автомобиль",
            VehicleCategory.Truck => "Грузовик",
            VehicleCategory.Motorcycle => "Мотоцикл",
            _ => category.ToString()
        };
    }
}
