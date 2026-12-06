using MarcusMedinaPro.ClassEnumerator;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("MarcusMedina.Reflection.ClassEnumerator: find classes by interface or base class.");
Console.WriteLine("This demo finds classes that implement an interface or inherit from a base class, and creates instances of them.");
Console.WriteLine();
Divider("ClassEnumerator Demo – Find classes by interface or inheritance");

// Demo 1: Find classes implementing an interface
Divider("Classes implementing IAbility");
var abilityClasses = EnumerateClasses<IAbility>.ListClassesByInterface();
foreach (var type in abilityClasses)
    Console.WriteLine($" - {type.Name}");

// Demo 2: Get instances of classes implementing IAbility
Divider("Instances of IAbility implementations");
var abilities = EnumerateClasses<IAbility>.GetClassesByInterface();
foreach (var ability in abilities)
    Console.WriteLine($" - {ability.Name} casts {ability.Cast()}");

// Demo 3: Find classes inheriting from a base class
Divider("Classes inheriting from SpellBase");
var spellTypes = EnumerateClasses<SpellBase>.ListClassesByInheritance();
foreach (var type in spellTypes)
    Console.WriteLine($" - {type.Name}");

// Demo 4: Get instances of SpellBase subclasses
Divider("Spell instances");
var spells = EnumerateClasses<SpellBase>.GetClassesByInheritance();
foreach (var spell in spells)
    Console.WriteLine($" - {spell.Name}: {spell.Effect()}");

// Demo 5: Using cache for performance
Divider("Cached lookup (faster on repeated calls)");
var cachedFirst = EnumerateClasses<IAbility>.GetClassesByInterface(useCache: true);
var cachedSecond = EnumerateClasses<IAbility>.GetClassesByInterface(useCache: true);
Console.WriteLine($"First call  : {cachedFirst.Count()} abilities");
Console.WriteLine($"Second call : {cachedSecond.Count()} abilities (from cache)");

Divider("DEMO COMPLETE – EnumerateClasses<T> finds your types automatically!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}

// --- Sample types for discovery ---

public interface IAbility
{
    string Name { get; }
    string Cast();
}

public abstract class SpellBase
{
    public abstract string Name { get; }
    public abstract string Effect();
}

public class Fireball : SpellBase, IAbility
{
    public override string Name => nameof(Fireball);
    public string Cast() => "Fireball! A blazing inferno engulfs the target!";
    public override string Effect() => "Deals 50 fire damage";
}

public class Heal : SpellBase, IAbility
{
    public override string Name => nameof(Heal);
    public string Cast() => "Heal! Warm light restores your wounds!";
    public override string Effect() => "Restores 30 HP";
}

public class Teleport : SpellBase, IAbility
{
    public override string Name => nameof(Teleport);
    public string Cast() => "Teleport! You vanish and reappear elsewhere!";
    public override string Effect() => "Moves caster to target location";
}

public class Invisibility : IAbility
{
    public string Name => "Invisibility";
    public string Cast() => "You fade into the shadows!";
}
