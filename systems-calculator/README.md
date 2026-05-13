# System of Equations Calculator.
## Someone asked where Cramer's Rule actually comes into place. So I made this. Built on .NET and Avalonia.

What is Cramer's Rule?
- So, given a system of equations such as the one given below:\
$ax + by + cz = j$\
$dx + ey + fz = k$\
$gx + hz + iz = l$

- And:

$`D = \begin{vmatrix}a&b&c\\d&e&f\\g&h&i\end{vmatrix}`$

$`D_x = \begin{vmatrix}j&b&c\\k&e&f\\l&h&i\end{vmatrix}`$

$`D_y = \begin{vmatrix}a&j&c\\d&k&f\\g&l&i\end{vmatrix}`$

$`D_z = \begin{vmatrix}a&b&j\\d&e&k\\g&h&l\end{vmatrix}`$

- Then:\
 $x=\frac{D_x}{D}$, $y=\frac{D_y}{D}$, and $z=\frac{D_z}{D}$

### Thing to note:
 - If an equation of the system is missing a variable, then the coeffecient of that variable for that equation is 0.
