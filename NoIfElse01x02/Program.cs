
///<多态及switch>

public interface IOrderHandler
{
    public void Handle();
}

public class BookOrderHandler : IOrderHandler
{
    public void Handle()
    {
        Console.WriteLine("BookOrderHandler.Handle");
    }
}

public class VideoOrderHandler : IOrderHandler
{
    public void Handle()
    {
        Console.WriteLine("VideoOrderHandler.Handle");
    }
}

public class OrderProcessor
{
    public IOrderHandler Create(string orderType)
    {
        switch (orderType)
        {
            case "Book":
                return new BookOrderHandler();
            case "Video":
                return new VideoOrderHandler();
            default:
                throw new ArgumentException("Invalid order type");
        }
    }
    public void Process(string orderType)
    {
        IOrderHandler handler = Create(orderType);
        handler.Handle();
    }
}
///<多态及switch/>

///<策略模式>
public interface IPaymentStrategy
{ 
void ProcessPayment();
}


public class CashPaymentStrategy : IPaymentStrategy
{
    public void ProcessPayment()
    {
        Console.WriteLine("Processing cash payment");
    }
}

public class CreditCardPaymentStrategy : IPaymentStrategy
{
    public void ProcessPayment()
    {
        Console.WriteLine("Processing credit card payment");
    }
}

public class PaymentProcessor
{
    public void ProcessPayment(IPaymentStrategy paymentStrategy)
    {
        paymentStrategy.ProcessPayment();
    }
}

///<策略模式/>

///<字典映射>
public class DiscountCalculator
{
    private Dictionary<string, Func<double, double>> _discountRules = new Dictionary<string, Func<double, double>>
    {
        { "vip", p => p * 0.2 },
        { "regular", p => p * 0.1 },
        { "new", p => p * 0.05 }
    };
    public double CalculateDiscount(string customerType, double amount)
    {
        if (_discountRules.TryGetValue(customerType, out var discountRule))
        {
            return discountRule(amount);  
        }
        return 0;
    }

}

///<字典映射/>

///<状态模式>
public interface IOrderState
{ 
void Process(OrderStatusManager context);
}

public class NewOrderState : IOrderState
{
    public void Process(OrderStatusManager context)
    {
        Console.WriteLine("Processing new order");
        context.SetState(new ShippedOrderState());
    }
}
public class ShippedOrderState : IOrderState
{
    public void Process(OrderStatusManager context)
    {
        Console.WriteLine("Processing shipped order");
        context.SetState(new DeliveredOrderState());
    }
}
public class DeliveredOrderState : IOrderState
{
    public void Process(OrderStatusManager context)
    {
        Console.WriteLine("Processing delivered order");
    }
}
public class OrderStatusManager
{ 
    private IOrderState _orederState { get; set; }
    public void SetState(IOrderState orderState)
    {
        _orederState = orderState;
    }
    public void Process()
    {
     _orederState.Process(this);
    }
}

///<状态模式/>

///<观察者模式>
public interface IObserver 
{
    void Update(string message);
}
public interface ISubject 
{
    void RegisterObserver(IObserver observer);
    void RemoveObserver(IObserver observer);
    void Notify();
}
public class Subject : ISubject
{
    private List<IObserver> _observers = new List<IObserver>();
    private string _state { get ; set; }
    public string SetState
    {
        get { return _state; }
        set
        {
            _state = value;
            Notify();
        }
    }
    public void RegisterObserver(IObserver observer)
    {
        _observers.Add(observer);
    }
    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
    }
    public void Notify()
    {
        foreach (var observer in _observers)
        {
            observer.Update(_state);
        }
    }
}
public class Observer : IObserver
{
    private string _name;
    public Observer(string name) 
    { 
    _name = name;
    }
    public string GetName()
    { 
    return _name;
    }
    public void Update(string message)
    {
        Console.WriteLine($"Observer{_name} received message: {message}");
    }
}
///<观察者模式/>

///<适配器模式>
public interface ITarget
{ 
    void Request();
}
public class Adaptee
{
    public void SpecificRequest()
    {
        Console.WriteLine("Adaptee.SpecificRequest is called");
    }
}
public class Adapter : ITarget
{
    private Adaptee _adaptee = new Adaptee();
    public void Request()
    {
        _adaptee.SpecificRequest();
    }
}

///<适配器模式/>

///<桥接模式>
public interface TV
{
    public void TuneChannel();
}
public abstract class RemoteControl
{
    public TV _tv;
    public void SetTV(TV tv)
    {
        this._tv = tv;
    }
    public abstract void SetChannel();
}
public class ConcreteRemote : RemoteControl
{
    public override void SetChannel()
    {
        _tv.TuneChannel();
    }
}
public class SonyTV : TV
{
    public void TuneChannel()
    {
        Console.WriteLine("SonyTV.TuneChannel is called");
    }
}
public class SamsungTV : TV
{
    public void TuneChannel()
    {
        Console.WriteLine("SamsungTV.TuneChannel is called");
    }
}
///<桥接模式/>

///<装饰者模式>
public abstract class Beverage
{ 
    public string description = "Unknown Beverage";
    public virtual string GetDescription() 
    {
    return description;
    }
public abstract float Cost();
}
public abstract class CondimentDecorator : Beverage
{
    
}
public class DerkBeverage : Beverage
{
    public DerkBeverage() 
    {
    description = "Derk Beverage";
    }
    public override float Cost()
    {
        return 1.0f;
    }
}

public class Milk : CondimentDecorator
{
    Beverage _beverage;
    public Milk(Beverage beverage)
    {
        _beverage = beverage;
    }
    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Milk";
    }
    public override float Cost()
    {
        return _beverage.Cost() + 0.1f;
    }
}

public class Sugar : CondimentDecorator
{
    Beverage _beverage;
    public Sugar(Beverage beverage)
    {
        _beverage = beverage;
    }
    public override string GetDescription()
    {
        return _beverage.GetDescription() + ", Sugar";
    }
    public override float Cost()
    {
        return _beverage.Cost() + 0.1f;
    }
}
///<装饰者模式/>

///<迭代器模式>
public interface IIterator
{ 
bool HasNext();
object Next();
}
public interface IMenu 
{ 
public IIterator CreateIterator();
}
public class MenuItem:MenuComponent
{
    public string Name { get; set; }
    public string Description { get; set; }
    public bool Vegetarian { get; set; }
    public float Price { get; set; }

    public MenuItem(string name, string description, bool vegetarian, float price)
    {
        Name = name;
        Description = description;
        Vegetarian = vegetarian;
        Price = price;
    }
    public override string GetName()
    {
        return Name;
    }
    public override string GetDescription()
    {
        return Description;
    }
    public override float GetPrice()
    {
        return Price;
    }
    public override bool IsVegetarian()
    {
        return Vegetarian;
    }
    public override void Print()
    {
        Console.WriteLine(" " + GetName());
        if (IsVegetarian())
        {
            Console.WriteLine("(v)");
        }
        Console.WriteLine(", " + GetPrice());
        Console.WriteLine("     -- " + GetDescription());
    }
}
public class DinerMenuIterator : IIterator
{ 
    public MenuItem[] Items { get; set; }
    public int Position { get; set; }
    public DinerMenuIterator(MenuItem[] items)
    {
        Items = items;
    }
    public bool HasNext()
    {
        if (Position >= Items.Length || Items[Position] == null)
        {
            return false;
        }
        return true;
    }
    public object Next()
    {
        MenuItem menuItem = Items[Position];
        Position = Position + 1;
        return menuItem;
    }
}
public class DinerMenu: IMenu
{
    static readonly int Max_Items = 6;
    private int numberOfImtes = 0;
    public MenuItem[] MenuItems { get; set; }
    public DinerMenu()
    {
        MenuItems = new MenuItem[Max_Items];
        AddItem("Vegetarian BLT", "(Fakin') Bacon with lettuce & tomato on whole wheat", true, 2.99f);
    }
    public void AddItem(string name, string description, bool vegetarian, float price) 
    {
        MenuItem menuItem = new MenuItem(name, description, vegetarian, price);
        if (numberOfImtes >= Max_Items)
        {
            Console.WriteLine("Sorry, menu is full!  Can't add item to menu");
        }
        else
        {
            MenuItems[numberOfImtes] = menuItem;
            numberOfImtes = numberOfImtes + 1;
        }
    }
    public IIterator CreateIterator()
    {
        return new DinerMenuIterator(MenuItems);
    }
}
public class BreakfastIterator : IIterator
{ 
    
    public List<MenuItem> MenuItems { get; set; }
    public int Position { get; set; }
    public BreakfastIterator(List<MenuItem> MenuItems)
    {
        this.MenuItems = MenuItems;
    }
    public bool HasNext()
    {
        if (Position >= MenuItems.Count || MenuItems[Position] == null)
        {
            return false;
        }
        return true;
    }
    public object Next()
    {
        MenuItem menuItem = MenuItems[Position];
        Position = Position + 1;
        return menuItem;
    }
}
public class BreakfastMenu: IMenu
{
    public List<MenuItem> MenuItems { get; set; }
    public BreakfastMenu()
    {
        MenuItems = new List<MenuItem>();
        AddItem("K&B's Pancake Breakfast", "Pancakes with scrambled eggs, and toast", true, 2.99f);
    }
    public void AddItem(string name, string description, bool vegetarian, float price)
    {
        MenuItem menuItem = new MenuItem(name, description, vegetarian, price);
        MenuItems.Add(menuItem);
    }
    public IIterator CreateIterator()
    {
        return new BreakfastIterator(MenuItems);
    }
}

public class NewMenu
{
    public BreakfastMenu BreakfastMenu;
    public DinerMenu DinerMenu;
    public NewMenu(BreakfastMenu breakfastMenu, DinerMenu dinerMenu)
    {
        BreakfastMenu = breakfastMenu;
        DinerMenu = dinerMenu;
    }
    public void PrintMenu()
    {
        IIterator breakfastIterator = BreakfastMenu.CreateIterator();
        IIterator dinerIterator = DinerMenu.CreateIterator();
        Console.WriteLine("Breakfast Menu:");
        PrintMenu(breakfastIterator);
        Console.WriteLine("Diner Menu:");
        PrintMenu(dinerIterator);
    }
    public void PrintMenu(IIterator iterator)
    {
        while (iterator.HasNext())
        {
            MenuItem menuItem = (MenuItem)iterator.Next();
            Console.WriteLine(menuItem.Name + ", " + menuItem.Price + " -- " + menuItem.Description);
        }
    }
}
///<迭代器模式/>

///<组合模式>
public abstract class MenuComponent
{ 
public virtual void Add(MenuComponent menuComponent)
    {
        throw new NotImplementedException();
    }
    public virtual void Remove(MenuComponent menuComponent)
    {
        throw new NotImplementedException();
    }
    public virtual MenuComponent GetChild(int i)
    {
        throw new NotImplementedException();
    }
    public virtual string GetName()
    {
        throw new NotImplementedException();
    }
    public virtual string GetDescription()
    {
        throw new NotImplementedException();
    }
    public virtual bool IsVegetarian()
    {
        throw new NotImplementedException();
    }
    public virtual float GetPrice()
    {
        throw new NotImplementedException();
    }
    public virtual void Print()
    {
        throw new NotImplementedException();
    }
}
public class Menu : MenuComponent
{
    public string Name { get; set; }
    public string Description { get; set; }
    List<MenuComponent> menuComponents = new List<MenuComponent>();
    private string v1;
    private string v2;

    public Menu(string v1, string v2)
    {
        this.v1 = v1;
        this.v2 = v2;
    }

    public override void Add(MenuComponent menuComponent)
    {
        menuComponents.Add(menuComponent);
    }
    public override void Remove(MenuComponent menuComponent)
    {
        menuComponents.Remove(menuComponent);
    }
    public override MenuComponent GetChild(int i)
    {
        return menuComponents[i];
    }
    public override void Print()
    {
        foreach (var menuComponent in menuComponents)
        {
            menuComponent.Print();
        }
    }
    public override string GetName()
    {
        return Name;
    }
    public override string GetDescription()
    {
        return Description;
    }
    public override bool IsVegetarian() {
        foreach (var menuComponent in menuComponents)
        {
            if (menuComponent.IsVegetarian())
            {
                return true;
            }
        }
        return false;
    }
    public override float GetPrice()
    {
        float price = 0;
        foreach (var menuComponent in menuComponents)
        {
            price += menuComponent.GetPrice();
        }
        return price;
    }
}
///<组合模式/>
///<外观模式>
public class Screen
{
    public void Down()
    {
        Console.WriteLine("Screen going down");
    }
    public void Up()
    {
        Console.WriteLine("Screen going up");
    }
}
public class light
{
    public void On()
    {
        Console.WriteLine("Light is on");
    }
    public void Off()
    {
        Console.WriteLine("Light is off");
    }
}
public class HomeTheaterFacade
{
    Screen screen = new Screen();
    light light = new light();

    public HomeTheaterFacade(Screen screen, light light)
    {
        this.screen = screen;
        this.light = light;
    }

    public void WatchMovie()
    {
        screen.Down();
        light.On();
        Console.WriteLine("Movie is playing");
    }
    public void EndMovie()
    {
        Console.WriteLine("Movie is over");
        light.Off();
        screen.Up();
    }
}
///<外观模式/>
public class Program
{
    public static void Main(string[] args)
    {
        ///<多态及switch>
        Console.WriteLine();
        Console.WriteLine("多态及switch:");
        OrderProcessor processor = new OrderProcessor();
        processor.Process("Book");
        processor.Process("Video");
        ///<多态及switch/>

        ///<策略模式>
        Console.WriteLine();
        Console.WriteLine("策略模式:");
        PaymentProcessor paymentProcessor = new PaymentProcessor();
        ///因为CashPaymentStrategy和CreditCardPaymentStrategy都实现了IPaymentStrategy接口，所以可以直接传入
        paymentProcessor.ProcessPayment(new CashPaymentStrategy());
        paymentProcessor.ProcessPayment(new CreditCardPaymentStrategy());
        ///<策略模式/>

        ///<字典映射>
        Console.WriteLine();
        Console.WriteLine("字典映射:");
        DiscountCalculator discountCalculator = new DiscountCalculator();
        double discount = discountCalculator.CalculateDiscount("vip",1000);
        Console.WriteLine($"结果：{discount}");
        ///<字典映射/>

        ///<状态模式>
        Console.WriteLine();
        Console.WriteLine("状态模式:");
        OrderStatusManager orderStatusManager = new OrderStatusManager();
        orderStatusManager.SetState(new NewOrderState());
        orderStatusManager.Process();
        orderStatusManager.Process();
        orderStatusManager.Process();
        ///<状态模式/>
        
        ///<观察者模式>
        Console.WriteLine();
        Console.WriteLine("观察者模式:");
        Subject subject = new Subject();
        IObserver observer1 = new Observer("100");
        IObserver observer2 = new Observer("101");
        subject.RegisterObserver(observer1);
        subject.RegisterObserver(observer2);
        subject.SetState = "New message";
        subject.RemoveObserver(observer1);
        subject.SetState = "Another message";
        ///<观察者模式/>

        ///<适配器模式>
        Console.WriteLine();
        Console.WriteLine("适配器模式:");
        Adapter adapter = new Adapter();
        adapter.Request();
        ///<适配器模式/>
        
        ///<桥接模式>
        Console.WriteLine();
        Console.WriteLine("桥接模式:");
        RemoteControl remoteControl = new ConcreteRemote();
        TV tv1 = new SonyTV();
        TV tv2 = new SamsungTV();
        remoteControl.SetTV(tv1);
        remoteControl.SetChannel();
        remoteControl.SetTV(tv2);
        remoteControl.SetChannel();
        ///<桥接模式/>
     
        ///<装饰者模式>
        Console.WriteLine();
        Console.WriteLine("装饰者模式:");
        Beverage beverage = new DerkBeverage();
        Console.WriteLine(beverage.GetDescription() + " $" + beverage.Cost());
        beverage = new Milk(beverage);
        Console.WriteLine(beverage.GetDescription() + " $" + beverage.Cost());
        beverage = new Sugar(beverage);
        Console.WriteLine(beverage.GetDescription() + " $" + beverage.Cost());
        ///<装饰者模式/>
        
        ///<迭代器模式>
        Console.WriteLine();
        Console.WriteLine("迭代器模式:");
        BreakfastMenu breakfastMenu = new BreakfastMenu();
        DinerMenu dinerMenu = new DinerMenu();
        new NewMenu(breakfastMenu, dinerMenu).PrintMenu();
        Console.WriteLine();
        ///<迭代器模式/>
        //组合模式使用了迭代器模式的实现
        ///<组合模式>
        Console.WriteLine();
        Console.WriteLine("组合模式:");
        MenuComponent breakfastMenu1 = new Menu("Breakfast", "Breakfast Menu");
        MenuComponent dinerMenu1 = new Menu("Diner", "Diner Menu");
        MenuComponent dessertMenu = new Menu("Dessert", "Dessert Menu");
        
        MenuComponent allMenus = new Menu("All Menus", "All menus combined");

        allMenus.Add(breakfastMenu1);
        allMenus.Add(dinerMenu1);

        breakfastMenu1.Add(new MenuItem("Pancake", "Pancake with scrambled eggs, and toast", true, 2.99f));
        dinerMenu1.Add(new MenuItem("Waffles", "Waffles with blueberries and strawberries", true, 3.59f));
        dessertMenu.Add(dessertMenu);

        dessertMenu.Add(new MenuItem("Apple Pie", "Apple pie with a flakey crust, topped with vanilla ice cream", true, 1.59f));

        allMenus.Print();
        ///<组合模式/>

        ///<外观模式>
        Console.WriteLine();
        Console.WriteLine("外观模式:");
        Screen screen = new Screen();
        light light = new light();
        HomeTheaterFacade homeTheaterFacade = new HomeTheaterFacade(screen, light);
        homeTheaterFacade.WatchMovie();
        homeTheaterFacade.EndMovie();
        ///<外观模式/>

        ///<享元模式>
        
        ///<享元模式/>
        
        ///<代理模式>
        ///<代理模式/>
        ///<责任链模式>
        ///<责任链模式/>
        ///<模板方法模式>
        ///<模板方法模式/>
        ///<命令模式>
        ///<命令模式/>
        ///<解释器模式>
        ///<解释器模式/>
        ///<复合模式>
        ///<复合模式/>
        ///<中介者模式>
        ///<中介者模式/>        
        ///<备忘录模式>
        ///<备忘录模式/>        
        ///<访问者模式>
        ///<访问者模式/>        
        ///<原型模式>
        ///<原型模式/>
        ///<建造者模式>
        ///<建造者模式/>
        ///<工厂模式>
        ///<工厂模式/>
        ///<抽象工厂>
        ///<抽象工厂/>
        ///<单例模式>
        ///<单例模式/>
    }
}
