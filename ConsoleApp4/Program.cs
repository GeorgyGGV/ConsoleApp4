
var bostan = new Farm("Bostan", 50, null, null);

var vegetables = new Garden("Vegetables", 20, null);
vegetables.add_plant(new Plant("Tomato", 10, "Spring", "Summer"));
vegetables.add_plant(new Plant("Carrot", 10, "Spring", "Summer"));
vegetables.add_plant(new Plant("Batat", 10, "Spring", "Summer"));
bostan.add_garden(vegetables);

var cowshed = new Building("cowshed", 20, 3, null);
var pigpen = new Building("pigpen", 10, 1, null);
var stable = new Building("stable", 15, 1, null);

var beef = new Product("Beef", 100);
var pork = new Product("Pork", 50);
var horseflesh = new Product("horseflesh", 100);

cowshed.add_animal(new Animal("Cow", beef));
cowshed.add_animal(new Animal("Calf", beef));
cowshed.add_animal(new Animal("Bull", beef));
cowshed.add_animal(new Animal("Kine", beef));

pigpen.add_animal(new Animal("Pig", pork));

bostan.add_building(cowshed);
bostan.add_building(pigpen);
bostan.add_building(stable);

cowshed.Report();
pigpen.Report();


bostan.Report();

public class Farm
{
    public Farm()
    {
    }
    public Farm(string name, decimal size, List<Garden?> garden, List<Building?> building)
    {
        Name = name;
        Size = (decimal)size;
        Building = new List<Building>();
        Garden = new List<Garden>();
    }

    public string Name { get; set; }
    public decimal Size { get; set; }
    public List<Garden> Garden { get; set; }
    public List<Building> Building { get; set; }

    public decimal used_garden_space()
    {
        {
            decimal used_garden_space = 0;
            foreach (var garden in Garden)
            {
                used_garden_space += garden.Size;
            }
            return used_garden_space;
        }
    }

    public decimal used_building_space()
    {
        {
            decimal used_building_space = 0;
            foreach (var building in Building)
            {
                used_building_space += building.Size;
            }
            return used_building_space;
        }
    }

    public decimal used_space()
    {
        {
            decimal used_space = 0;
            return used_space = used_building_space() + used_garden_space();
        }
    }

    public decimal filled_space()
    {
        {
            decimal filled_space = 0;
            return filled_space = (used_building_space() + used_garden_space())/Size *100;
        }
    }

    public bool add_garden(Garden garden)
    {
        if (garden.Size + used_space() > Size)
        {
            Console.WriteLine($" Farm {Name} has no more space. And {garden.Name} cannot be built in the farm.g");
            return false;
        }
        else
        {
            Garden.Add(garden);
            return true;
        }
    }

    public bool add_building(Building building)
    {
        if (building.Size + used_space() > Size)
        {
            Console.WriteLine($" Farm {Name} has no more space. And {building.Name} cannot be built in the farm b");
            return false;
        }
        else
        {
            Building.Add(building);
            return true;
        }
    }

    public void Report()
    {
        Console.WriteLine($"Farm Details: {Name} have {Size} and it is filled by {filled_space()} %, also there are:");
        Console.Write("Gardens:");
        foreach (var garden in Garden)
        {
            Console.Write($" {garden.Name}-{garden.Size} ");
        }
        Console.WriteLine();
        Console.Write("Building:");
        foreach (var building in Building)
        {
            Console.Write($" {building.Name}-{building.Size} ");
        }
    }
}

public class Garden
{
    public Garden()
    {
    }
    public Garden(string name, decimal size, Plant plant)
    {
        Name = name;
        Size = (decimal)size;
        Plant = new List<Plant>();

    }

    public string Name { get; set; }
    public decimal Size { get; set; }
    public List<Plant?> Plant { get; set; }

    public decimal used_space() { 
        {
            decimal used_space = 0;
            if (Plant is not null)
            {
                foreach (var plant in Plant)
                {
                    used_space += plant.Size;
                }
                return used_space;

            }
            else
            {
                return 0;
            }
                
        }
    }

    public bool add_plant(Plant plant)
    {
        if (plant.Size + used_space() > Size)
        {
            Console.WriteLine($" Garden {Name} is full and {plant.Name} cannot be seasoned");
            return false;
        }
        else
        {
            Plant.Add(plant);
            return true;
        }
    }

    public void Report()
    {
        Console.WriteLine($"Garden Details: {Name} takes {Size} of farm, things that are seasoned there:");
        foreach (var plant in Plant)
        {
            Console.WriteLine($"{plant.Name} - {plant.Size}");
        }
    }
}

public class Plant
{
    public Plant()
    {
    }
    public Plant(string? name, decimal size, string planting_season, string harvest_season)
    {
        Name = name;
        Size = size;
        Planting_season = planting_season;
        Harvest_season = harvest_season;
    }

    public string Name { get; set; }
    public decimal Size { get; set; }
    public string Planting_season { get; set; }
    public string Harvest_season { get; set; }

    public void Report()
    {
        Console.WriteLine($"Plant Details: {Name} takes {Size} of garden, planting season is in {Planting_season}, harvest season is in {Harvest_season}.");
    }
}



public class Building
{
    public Building()
    {
    }
    public Building(string name, decimal size, int capacity, Animal animal)
    {
        Name = name;
        Size = (decimal)size;
        Capacity = (int)capacity;
        Animal = new List<Animal>();
    }

    public string? Name { get; set; }
    public decimal Size { get; set; }
    public int Capacity { get; set; }
    public List<Animal> Animal { get; set; }

    public bool add_animal(Animal animal)
    {
        if (Animal.Count >= Capacity)
        {
            Console.WriteLine($" Building {Name} is full");
            return false;
        }
        else
        {
            Animal.Add(animal);
            return true;
        }
    }

    public void Report()
    {
        Console.WriteLine($"Building Details: {Name} takes {Size} of farm, the capacity is {Capacity} where are inhabited:");
        foreach (var animal in Animal)
        {
            Console.WriteLine($"{animal.Name}");
        }
    }
}

public class Animal
{
    public Animal()
    {
    }
    public Animal(string name, Product product)
    {
        Name = name;
    }

    public string Name { get; set; }
    public Product Product { get; set; }

    public void Report()
    {
        Console.WriteLine($"Animal Details: From {Name} is produced {Product}.");
    }
}

public class Product
{
    public Product()
    {
    }
    public Product(string name, decimal weight)
    {
        Name = name;
        Weight = weight;
    }

    public string Name { get; set; }
    public decimal Weight { get; set; }

    public void Report()
    {
        Console.WriteLine($"Product Details: {Name} weights {Weight}.");
    }
}

