DROP DATABASE IF EXISTS BADFoodApp;
CREATE DATABASE BADFoodApp;


CREATE TABLE Cook
(
    cook_id INT PRIMARY KEY IDENTITY(1,1),
    cpr NVARCHAR(50) UNIQUE NOT NULL,
    navn NVARCHAR(100) NOT NULL,
    adresse NVARCHAR(100) NOT NULL,
    telefon NVARCHAR(20) NOT NULL
);


CREATE TABLE Customer
(
    customer_id INT PRIMARY KEY IDENTITY(1,1),
    adresse NVARCHAR(100) NOT NULL,
    telefon NVARCHAR(20) NOT NULL,
    betaling NVARCHAR(50) NOT NULL
);

CREATE TABLE Cyclist
(
    cyclist_id INT PRIMARY KEY IDENTITY(1,1),
    telefon NVARCHAR(20) NOT NULL,
    Cykel NVARCHAR(100) NOT NULL
);

CREATE TABLE Dish
(
    Dish_id INT PRIMARY KEY IDENTITY(1,1),
    navn NVARCHAR(100) NOT NULL,
    pris NVARCHAR(50) NOT NULL,
    antal INT NOT NULL,
    [start] TIME NOT NULL,
    [slut] TIME NOT NULL,
    cook_id INT NOT NULL FOREIGN KEY REFERENCES Cook(cook_id)
);

CREATE TABLE [Order]
(
    order_id INT PRIMARY KEY IDENTITY(1,1),
    tidspunkt DATETIME NOT NULL,
    total NVARCHAR(50) NOT NULL,
    customer_id INT NOT NULL FOREIGN KEY REFERENCES Customer(customer_id),
);

CREATE TABLE OrderDish
(
    orderdish_id INT PRIMARY KEY IDENTITY(1,1),
    antal INT NOT NULL,
    order_id INT NOT NULL FOREIGN KEY REFERENCES [Order](order_id),
    dish_id INT NOT NULL FOREIGN KEY REFERENCES Dish(dish_id)
);

CREATE TABLE Trip
(
    trip_id INT PRIMARY KEY IDENTITY(1,1),
    [start] DATETIME NOT NULL,
    [slut] DATETIME NOT NULL,
    løn INT NOT NULL,
    cyclist_id INT NOT NULL FOREIGN KEY REFERENCES Cyclist(cyclist_id)
);

CREATE TABLE Rute
(
    rute_id INT PRIMARY KEY IDENTITY(1,1),
    adresse NVARCHAR(100) NOT NULL,
    tidspunkt DATETIME NOT NULL,
    [type] NVARCHAR(20) NOT NULL,
    trip_id INT NOT NULL FOREIGN KEY REFERENCES Trip(trip_id)
);

CREATE TABLE Rating
(
    rating_id INT PRIMARY KEY IDENTITY(1,1),
    stjerner DECIMAL(2,1) NOT NULL,
    --dobbelttjek
    kommentar NVARCHAR(500) NULL,
    cook_id INT NOT NULL FOREIGN KEY REFERENCES Cook(cook_id),
    customer_id INT NOT NULL FOREIGN KEY REFERENCES Customer(customer_id)
);
