// Listing 22.19: patterns that cannot match (build only)
Pet pet = new Cat("Tom");

bool a = pet is Pet;                    // CS8121: patterns test the Value, which is never a Pet
bool b = pet is string;                 // CS8121: no case type is compatible with string
string c = pet switch
{
    Animal animal => animal.Name,
    Cat cat => "cat",                   // CS8510: every Cat is an Animal
};
bool d = pet.Value is Pet;              // allowed: Value is an object, which could be a Pet

Habitat habitat = pet;
bool e = habitat is Cat;                // CS8121: a Habitat holds a Pet or a Fish, never a Cat
bool f = habitat is Pet p && p is Cat;  // allowed: one level at a time

union Pet(Cat, Dog);
union Habitat(Pet, Fish);

record class Animal(string Name);
record class Cat(string Name) : Animal(Name);
record class Dog(string Name) : Animal(Name);
record class Fish(string Name);
