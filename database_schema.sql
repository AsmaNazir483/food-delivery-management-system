DROP DATABASE IF EXISTS fooddelivery1;
CREATE DATABASE fooddelivery1;
USE fooddelivery1;

CREATE TABLE customers (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    name       VARCHAR(100) NOT NULL,
    email      VARCHAR(150) NOT NULL UNIQUE,
    phone      VARCHAR(20)  NOT NULL,
    address    TEXT         NOT NULL,
    password   VARCHAR(255) NOT NULL,
    created_at DATETIME DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE restaurants (
    id      INT AUTO_INCREMENT PRIMARY KEY,
    name    VARCHAR(150) NOT NULL,
    cuisine VARCHAR(100),
    address VARCHAR(255)
);

CREATE TABLE drivers (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    name         VARCHAR(100) NOT NULL,
    phone        VARCHAR(20)  NOT NULL,
    vehicle_reg  VARCHAR(50),
    is_available TINYINT(1) DEFAULT 1
);

CREATE TABLE menu_items (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    restaurant_id INT NOT NULL,
    name          VARCHAR(150) NOT NULL,
    price         FLOAT NOT NULL,
    FOREIGN KEY (restaurant_id) REFERENCES restaurants(id) ON DELETE CASCADE
);

-- Orders: ON DELETE CASCADE so admin can remove a customer and their orders go too
CREATE TABLE orders (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    customer_id   INT NOT NULL,
    restaurant_id INT NOT NULL,
    items         TEXT NOT NULL,
    total_amount  FLOAT NOT NULL,
    status        VARCHAR(50) DEFAULT 'Pending',
    driver_name   VARCHAR(100),
    order_date    DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (customer_id)   REFERENCES customers(id) ON DELETE CASCADE,
    FOREIGN KEY (restaurant_id) REFERENCES restaurants(id)
);

-- Complaints: ON DELETE CASCADE so removing a customer clears their complaints too
CREATE TABLE complaints (
    id           INT AUTO_INCREMENT PRIMARY KEY,
    customer_id  INT NOT NULL,
    subject      VARCHAR(200) NOT NULL,
    message      TEXT NOT NULL,
    status       VARCHAR(50) DEFAULT 'Open',
    submitted_at DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (customer_id) REFERENCES customers(id) ON DELETE CASCADE
);

-- ─── Seed Data ────────────────────────────────────────────────────────────────

INSERT INTO restaurants (name, cuisine, address) VALUES
('Pizza Palace',     'Italian',   'Gulberg III, Lahore'),
('Bundu Khan',       'Pakistani', 'MM Alam Road, Lahore'),
('Howdy',            'American',  'DHA Phase 5, Lahore'),
('Tabaq Restaurant', 'Desi BBQ',  'Johar Town, Lahore');

INSERT INTO drivers (name, phone, vehicle_reg, is_available) VALUES
('Ali Hassan',  '0300-1234567', 'LHR-1234', 1),
('Usman Raza',  '0311-9876543', 'LHR-5678', 1),
('Bilal Ahmed', '0321-1111222', 'LHR-9999', 1),
('Kamran Shah', '0333-4445556', 'LHR-7777', 1);

INSERT INTO menu_items (restaurant_id, name, price) VALUES
(1,'Margherita Pizza',850),(1,'Pepperoni Pizza',1100),
(1,'BBQ Chicken Pizza',1200),(1,'Garlic Bread',350),
(2,'Chicken Karahi',1500),(2,'Mutton Karahi',2200),
(2,'Seekh Kabab (6 pcs)',800),(2,'Naan',50),
(3,'Classic Burger',650),(3,'Double Smash Burger',950),
(3,'Loaded Fries',450),(3,'Fried Chicken Combo',850),
(4,'Mixed BBQ Platter',2500),(4,'Chicken Tikka',1200),
(4,'Daal Makhni',550),(4,'Raita',150);
