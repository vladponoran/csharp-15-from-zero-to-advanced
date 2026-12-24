// Listing 22.14: conversions that do not exist (build only)
Dog rex = new Dog("Rex");
Pet pet = rex;

Habitat habitat = rex;        // CS0029: Dog -> Pet -> Habitat would need two conversions
Pet nobody = null;            // CS0037: no case type is chosen for null, and Pet is a struct
Dog back = pet;               // CS0029: no conversion from a union to a case type
Dog cast = (Dog)pet;          // CS0030: not even an explicit one
Pet[] kennel = new Dog[2];    // CS0029: arrays of a case type are not arrays of the union
Code code = 5;                // CS0457: int fits both constructors, and neither is better

union Pet(Cat, Dog);
union Habitat(Pet, Fish);
union Code(IComparable, IFormattable);

record class Cat(string Name);
record class Dog(string Name);
record class Fish(string Name);
