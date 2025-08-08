# DCIT 318 - Programming II Assignment 2

## Object-Oriented Programming in C#

Three C# console applications demonstrating OOP concepts: Inheritance, Abstract Classes, and Interfaces.

## Project Structure
```
dcit318-assignment2-[ID]/
├── InheritanceOveride/          # Inheritance and Overriding
├── AbstractClasses/        # Abstract Classes and Methods  
├── InterfacesDemo/           # Interfaces
└── README.md
```

## Applications

### 1. InheritanceDemo
- **Base class**: `Animal` with virtual `MakeSound()` method
- **Derived classes**: `Dog` (prints "Bark"), `Cat` (prints "Meow")
- **Demonstrates**: Method overriding and polymorphism

### 2. AbstractClassDemo
- **Abstract class**: `Shape` with abstract `GetArea()` method
- **Concrete classes**: `Circle` and `Rectangle` implementing area calculations
- **Demonstrates**: Abstract classes forcing method implementation

### 3. InterfaceDemo
- **Interface**: `IMovable` with `Move()` method
- **Implementations**: `Car` and `Bicycle` classes
- **Demonstrates**: Interface contracts and polymorphism

## How to Run

```bash
# Clone repository
git clone https://github.com/yourusername/dcit318-assignment2-[11024002].git
cd dcit318-assignment2-[11024002]

# Run each application
cd InheritanceDemo && dotnet run
cd ../AbstractClassDemo && dotnet run  
cd ../InterfaceDemo && dotnet run
```

## Expected Output

**InheritanceDemo:**
```
Animal says: Some generic sound
Dog says: Bark
Cat says: Meow
```

**AbstractClassDemo:**
```
Circle with radius 5: Area = 78.54
Rectangle with width 4 and height 6: Area = 24.00
```

**InterfaceDemo:**
```
Car is moving
Bicycle is moving
```

## Git Commits
- Task 1: Inheritance and Method Overriding implementation
- Task 2: Abstract Classes and Methods implementation  
- Task 3: Interfaces implementation

---
**Student ID**: [11024002] | **Course**: DCIT 318