# Library Management System

## Overview
This project is a simple Library Management System developed using C# and Object-Oriented Programming (OOP) principles.
The system allows library members to borrow and return books while keeping track of borrowing records. The project demonstrates core OOP concepts such as encapsulation, inheritance, composition, and class relationships.

## Features

* Add books to the library
* Borrow available books
* Return borrowed books
* Track borrowing records
* Support different member types:
  * Student Members
  * Staff Members
* Log system activities

---

## Project Structure
### Book
Represents a book in the library.

**Attributes**
* Id
* Name
* Author
* IsAvailable

**Methods**
* Borrow()
* Return()
* Add()
---
### Author
Represents the author of a book.

**Attributes**
* Id
* Name

---

### Member
Represents a library member.

**Attributes**
* Id
* Name
* PhoneNumber

---

### StudentMember
Inherits from Member and represents student users.
**Additional Attribute**
* School

---

### StaffMember
Inherits from Member and represents staff users.

**Additional Attribute**
* Faculty

---

### Borrowing
Represents a borrowing transaction.

**Attributes**
* Id
* Book
* Member
* DateBorrowed
* ReturnDate
* IsReturned

**Methods**
* ReturnBook()

---

### LibraryService
Manages library operations.

**Collections**
* Books
* Members
* Borrowings

**Methods**
* AddBook()
* BorrowBook()
* ReturnBook()

---

### Logger
Provides simple logging functionality.

**Methods**
* Log()

---

## OOP Concepts Applied

### Encapsulation
Properties such as `Id` use private setters to protect data integrity.

### Inheritance
* StudentMember inherits from Member
* StaffMember inherits from Member

### Composition
Borrowing contains references to both Book and Member objects.

### Abstraction
Library operations are managed through the LibraryService class.

## Technologies Used
* C#
* .NET
* Object-Oriented Programming (OOP)

---
Developed as a mini project for learning and applying Object-Oriented Programming concepts in C#.
<img width="2888" height="4050" alt="Blank diagram" src="https://github.com/user-attachments/assets/bbf24973-c8e8-4e0d-a7af-f1fb92a262ae" />
