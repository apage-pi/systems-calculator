using Avalonia.Controls;
using systems_calculator.ModuleClasses;
using System;

namespace systems_calculator.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        
        /* Test for the SystemSolver.SolveSystem Method
        var testX = (1.0, 2.0, 1.0);
        var testY = (1.0, -1.0, 2.0);
        var testZ = (1.0, 3.0, -1.0);
        var testEquals = (6.0, 14.0, -2.0);
        var testOutput = SystemSolver.SolveSystem(testX, testY, testZ, testEquals);
        Console.WriteLine(testOutput.x);
        Console.WriteLine(testOutput.y);
        Console.WriteLine(testOutput.z); */
    }
}