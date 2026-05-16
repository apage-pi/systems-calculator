using System.Collections.Generic;
using MathNet.Numerics.LinearAlgebra;

namespace systems_calculator.ModuleClasses;

public class SystemSolver
{
    private static (double x, double y, double z) SolveSystem((double x1, double x2, double x3) xVals, (double y1, double y2, double y3) yVals, (double z1, double z2, double z3) zVals, (double e1, double e2, double e3) equalVals)
    {
        var makeMatrix = Matrix<double>.Build;
        var matrixD = makeMatrix.DenseOfArray(new[,]
        {
            { xVals.x1, yVals.y1, zVals.z1}, 
            { xVals.x2, yVals.y2, zVals.z2},
            { xVals.x3, yVals.y3, zVals.z3},
        });
        var matrixDx = makeMatrix.DenseOfArray(new[,]
        {
            { equalVals.e1, yVals.y1, zVals.z1}, 
            { equalVals.e2, yVals.y2, zVals.z2},
            { equalVals.e3, yVals.y3, zVals.z3},
        });
        var matrixDy = makeMatrix.DenseOfArray(new[,]
        {
            { xVals.x1, equalVals.e1, zVals.z1}, 
            { xVals.x2, equalVals.e2, zVals.z2},
            { xVals.x3, equalVals.e3, zVals.z3},
        });
        var matrixDz = makeMatrix.DenseOfArray(new[,]
        {
            { xVals.x1, yVals.y1, equalVals.e1}, 
            { xVals.x2, yVals.y2, equalVals.e2},
            { xVals.x3, yVals.y3, equalVals.e3},
        });
        var detD = matrixD.Determinant();
        var detDx = matrixDx.Determinant();
        var detDy = matrixDy.Determinant();
        var detDz = matrixDz.Determinant();
        var x = detDx / detD;
        var y = detDy / detD;
        var z = detDz / detD;
        return (x, y, z);
    }
}