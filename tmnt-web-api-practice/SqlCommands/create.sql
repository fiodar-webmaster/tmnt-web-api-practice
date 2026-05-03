-- DROP TABLES IF THEY EXIST TO RESET
IF OBJECT_ID('OrderItems', 'U') IS NOT NULL DROP TABLE OrderItems;
IF OBJECT_ID('Orders', 'U') IS NOT NULL DROP TABLE Orders;
IF OBJECT_ID('Pizzas', 'U') IS NOT NULL DROP TABLE Pizzas;
IF OBJECT_ID('Turtles', 'U') IS NOT NULL DROP TABLE Turtles;

-- 1. CREATE TABLES
CREATE TABLE Turtles (
                         IdTurtle INT IDENTITY(1,1) PRIMARY KEY,
                         Name NVARCHAR(100) NOT NULL,
                         Weapon NVARCHAR(100) NOT NULL
);

CREATE TABLE Pizzas (
                        IdPizza INT IDENTITY(1,1) PRIMARY KEY,
                        Name NVARCHAR(200) NOT NULL,
                        Price DECIMAL(10,2) NOT NULL
);

CREATE TABLE Orders (
                        IdOrder INT IDENTITY(1,1) PRIMARY KEY,
                        OrderDate DATETIME NOT NULL,
                        Notes NVARCHAR(300),
                        IdTurtle INT NOT NULL FOREIGN KEY REFERENCES Turtles(IdTurtle)
);

CREATE TABLE OrderItems (
                            IdOrder INT NOT NULL FOREIGN KEY REFERENCES Orders(IdOrder),
                            IdPizza INT NOT NULL FOREIGN KEY REFERENCES Pizzas(IdPizza),
                            PriceAtOrder DECIMAL(10,2) NOT NULL,
                            PRIMARY KEY (IdOrder, IdPizza)
);

-- 2. SEED DATA
INSERT INTO Turtles (Name, Weapon) VALUES
                                       ('Leonardo', 'Twin Katanas'),
                                       ('Michelangelo', 'Nunchucks'),
                                       ('Donatello', 'Bo Staff'),
                                       ('Raphael', 'Twin Sais');

INSERT INTO Pizzas (Name, Price) VALUES
                                     ('New York Pepperoni', 15.99),
                                     ('Sewer Supreme', 18.50),
                                     ('Marshmallow & Anchovy', 12.00);

INSERT INTO Orders (OrderDate, Notes, IdTurtle) VALUES
                                                    ('2024-05-10 18:30:00', 'Leave by the manhole cover.', 2), -- Mikey's order
                                                    ('2024-05-12 20:00:00', 'Extra napkins for the staff.', 3); -- Donnie's order

INSERT INTO OrderItems (IdOrder, IdPizza, PriceAtOrder) VALUES
                                                            (1, 1, 14.99), -- Mikey got Pepperoni at a discount
                                                            (1, 3, 12.00), -- Mikey got Marshmallow & Anchovy
                                                            (2, 2, 18.50); -- Donnie got Sewer Supreme