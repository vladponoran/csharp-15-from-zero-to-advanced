// Listing 21.27: conversion operators that the compiler refuses
Console.WriteLine("never runs");

interface IPriced { }
class Item { }

class Book : Item
{
    public static implicit operator IPriced(Book b) => null!;   // to an interface
    public static implicit operator Item(Book b) => b;          // to a base class
    public static implicit operator object(Book b) => b;        // to object, also a base class
    public static implicit operator Book(Book b) => b;          // to itself
    public static implicit operator int(string s) => 0;         // Book is on neither side
    public static implicit operator double(Book b) => 0;
    public static explicit operator double(Book b) => 0;        // both implicit and explicit
    public static implicit operator Ebook(Book b) => new Ebook(); // to a derived class
    public static implicit operator checked long(Book b) => 0;  // implicit cannot be checked
}

class Ebook : Book { }
