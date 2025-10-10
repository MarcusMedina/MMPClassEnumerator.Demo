using System;
using MarcusMedina.MMPClassEnumerator;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Divider("MMPClassEnumerator Demo");
Intro();

Demo1();
Demo2();
Demo3();
FinalDemo();

Divider("DEMO COMPLETE – Check out the NuGet package!");

void Divider(string title)
{
    Console.WriteLine("\n=============================================");
    Console.WriteLine(" " + title);
    Console.WriteLine("=============================================\n");
}

void Intro()
{
    Console.WriteLine("Welcome! Watch the package functionality unfold.\n");
}

void Demo1()
{
    Divider("Feature 1 - Demo");
    // TODO: Add demo code here
    Console.WriteLine("Feature 1 demonstration");
}

void Demo2()
{
    Divider("Feature 2 - Demo");
    // TODO: Add demo code here
    Console.WriteLine("Feature 2 demonstration");
}

void Demo3()
{
    Divider("Feature 3 - Demo");
    // TODO: Add demo code here
    Console.WriteLine("Feature 3 demonstration");
}

void FinalDemo()
{
    Divider("Grand Finale");
    // TODO: Show off complex usage
    Console.WriteLine("Advanced functionality demonstration");
}
