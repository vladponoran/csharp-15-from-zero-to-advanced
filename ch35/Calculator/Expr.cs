namespace Calculator;

// An arithmetic expression as a tree of records. The hierarchy is closed at two levels,
// so every switch over Expr can be checked by the compiler without a discard.
public closed record Expr;

public sealed record Num(double Value) : Expr;
public sealed record Var(string Name) : Expr;
public sealed record Neg(Expr Operand) : Expr;
public sealed record Call(string Function, Expr Argument) : Expr;

public closed record Binary(Expr Left, Expr Right) : Expr;
public sealed record Add(Expr Left, Expr Right) : Binary(Left, Right);
public sealed record Sub(Expr Left, Expr Right) : Binary(Left, Right);
public sealed record Mul(Expr Left, Expr Right) : Binary(Left, Right);
public sealed record Div(Expr Left, Expr Right) : Binary(Left, Right);
public sealed record Pow(Expr Left, Expr Right) : Binary(Left, Right);
