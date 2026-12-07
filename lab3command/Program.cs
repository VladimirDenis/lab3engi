using System;
using System.Collections.Generic;

class Lift
{
    public const int MaxFloor = 9;
    public int Floor { get; set; } = 1;
    public bool DoorOpen { get; set; } = false;

    public override string ToString() =>
        $"этаж {Floor}, дверь {(DoorOpen ? "открыта" : "закрыта")}";
}
abstract class Command
{
    protected readonly Lift Lift;
    public abstract string Name { get; }

    protected Command(Lift lift)
    {
        Lift = lift;
    }

    public abstract bool Execute();
    public abstract void Undo();
}

class MoveUpCommand : Command
{
    public MoveUpCommand(Lift lift) : base(lift) { }
    public override string Name => "Вверх";

    public override bool Execute()
    {
        if (Lift.DoorOpen) { Console.WriteLine("Нельзя ехать с открытой дверью"); return false; }
        if (Lift.Floor >= Lift.MaxFloor) { Console.WriteLine("Лифт уже на верхнем этаже"); return false; }
        Lift.Floor++;
        Console.WriteLine($"Лифт поднялся на этаж {Lift.Floor}");
        return true;
    }

    public override void Undo()
    {
        Lift.Floor--;
        Console.WriteLine($"Отмена: лифт вернулся на этаж {Lift.Floor}");
    }
}

class MoveDownCommand : Command
{
    public MoveDownCommand(Lift lift) : base(lift) { }
    public override string Name => "Вниз";

    public override bool Execute()
    {
        if (Lift.DoorOpen) { Console.WriteLine("Нельзя ехать с открытой дверью"); return false; }
        if (Lift.Floor <= 1) { Console.WriteLine("Лифт уже на нижнем этаже"); return false; }
        Lift.Floor--;
        Console.WriteLine($"Лифт спустился на этаж {Lift.Floor}");
        return true;
    }

    public override void Undo()
    {
        Lift.Floor++;
        Console.WriteLine($"Отмена: лифт вернулся на этаж {Lift.Floor}");
    }
}

class OpenDoorCommand : Command
{
    public OpenDoorCommand(Lift lift) : base(lift) { }
    public override string Name => "Открыть дверь";

    public override bool Execute()
    {
        if (Lift.DoorOpen) { Console.WriteLine("Дверь уже открыта"); return false; }
        Lift.DoorOpen = true;
        Console.WriteLine("Дверь открыта");
        return true;
    }

    public override void Undo()
    {
        Lift.DoorOpen = false;
        Console.WriteLine("Отмена: дверь закрыта");
    }
}

class CloseDoorCommand : Command
{
    public CloseDoorCommand(Lift lift) : base(lift) { }
    public override string Name => "Закрыть дверь";

    public override bool Execute()
    {
        if (!Lift.DoorOpen) { Console.WriteLine("Дверь уже закрыта"); return false; }
        Lift.DoorOpen = false;
        Console.WriteLine("Дверь закрыта");
        return true;
    }

    public override void Undo()
    {
        Lift.DoorOpen = true;
        Console.WriteLine("Отмена: дверь снова открыта");
    }
}

class CommandHistory
{
    private readonly Stack<Command> _stack = new Stack<Command>();

    public int Count => _stack.Count;

    public void Push(Command command) => _stack.Push(command);
    public Command Pop() => _stack.Pop();

    public string AsText()
    {
        var names = new List<string>();
        foreach (var c in _stack) names.Add(c.Name);
        names.Reverse();
        return names.Count == 0 ? "(пусто)" : string.Join(" -> ", names);
    }
}

class LiftControl
{
    private readonly CommandHistory _history = new CommandHistory();

    public int HistoryCount => _history.Count;
    public string HistoryText => _history.AsText();

    public void Execute(Command command)
    {
        Console.WriteLine($"Команда: {command.Name}");
        if (command.Execute())
            _history.Push(command);
    }

    public void UndoLast()
    {
        if (_history.Count == 0)
        {
            Console.WriteLine("   История пуста, отменять нечего");
            return;
        }
        Command command = _history.Pop();
        Console.WriteLine($"Отмена команды: {command.Name}");
        command.Undo();
    }

    public void UndoLast(int count)
    {
        for (int i = 0; i < count; i++)
            UndoLast();
    }
}

class Program
{
    static void Main()
    {
        var rnd = new Random();

        while (true)
        {
            Console.Clear();
            var lift = new Lift();
            var control = new LiftControl();

            Console.WriteLine($"Начальное состояние: {lift}");
            Console.WriteLine();

            for (int i = 0; i < 8; i++)
            {
                Command command;
                switch (rnd.Next(4))
                {
                    case 0: command = new MoveUpCommand(lift); break;
                    case 1: command = new MoveDownCommand(lift); break;
                    case 2: command = new OpenDoorCommand(lift); break;
                    default: command = new CloseDoorCommand(lift); break;
                }
                control.Execute(command);
            }

            Console.WriteLine();
            Console.WriteLine($"Состояние: {lift}");
            Console.WriteLine($"История ({control.HistoryCount}): {control.HistoryText}");
            Console.WriteLine();

            Console.WriteLine("Отменяем 3 последние команды:");
            control.UndoLast(3);

            Console.WriteLine();
            Console.WriteLine($"Состояние: {lift}");
            Console.WriteLine($"История ({control.HistoryCount}): {control.HistoryText}");

            Console.WriteLine();
            Console.WriteLine("Enter - ещё раз");
            string input = Console.ReadLine();
            if (input != null && input.Trim().ToLower() == "q")
                break;
        }
    }
}