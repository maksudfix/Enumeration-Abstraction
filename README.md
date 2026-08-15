# Payment Management System

A simple C# Console Application that simulates a POS payment system using abstract classes, inheritance, polymorphism, enums, method overriding, and exception handling. 

## Features

* Support Credit Card, Debit Card, Digital Wallet, and Cash payments
* Validate card PINs and digital wallet credentials
* Check available balance before payment
* Calculate and update remaining balance
* Support Bkash, Nagad, Rocket, and GooglePay
* Use different payment methods through polymorphism
* Handle invalid input and errors
* Display payment status and confirmation messages

## Code Structure
PaymentType
 ├── CreditCardPayment
 ├── DebitCardPayment
 ├── DigitalWalletPayment
 └── CashPayment

Payment (Abstract Class)
 ├── Amount
 ├── Type
 └── PaymentMethod()
       │
       ├── CreditCardPayment : Payment
       │    ├── PIN
       │    ├── Balance
       │    └── PaymentMethod()
       │
       ├── DebitCardPayment : Payment
       │    ├── PIN
       │    ├── Balance
       │    └── PaymentMethod()
       │
       ├── DigitalWalletPayment : Payment
       │    ├── Number
       │    ├── PIN
       │    ├── Balance
       │    ├── Provider
       │    └── PaymentMethod()
       │
       └── CashPayment : Payment
            └── PaymentMethod()

PaymentSystem
 └── Main()
      ├── Enter Payment Amount
      ├── Select Payment Method
      ├── Select Wallet Provider
      └── Process Payment

## OOP Concepts Used

* Abstraction — `Payment` defines the common payment structure.
* Inheritance — Payment classes inherit from `Payment`.
* Polymorphism — `PaymentMethod()` behaves differently for each payment type.
* Method Overriding — Each payment class implements its own `PaymentMethod()`.
* Enum — `PaymentType` and `DigitalWallets` define payment options.
* Exception Handling — `try-catch` handles payment errors.
* Encapsulation — Payment details are managed through class members.

## Payment Methods

* Credit Card    
* Debit Card   
* Digital Wallet 
* Cash
* Digital Wallets
    - Bkash
    - Nagad
    - Rocket
    - GooglePay

## Technologies

*C# • .NET Console Application • OOP • Abstraction • Inheritance • Polymorphism • Enum • Method Overriding • Exception Handling • Console I/O*
