CREATE DATABASE IF NOT EXISTS coffee_delivery CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE coffee_delivery;
SET FOREIGN_KEY_CHECKS=0;
DROP TABLE IF EXISTS reviews; DROP TABLE IF EXISTS order_items; DROP TABLE IF EXISTS orders; DROP TABLE IF EXISTS order_statuses; DROP TABLE IF EXISTS delivery_zones; DROP TABLE IF EXISTS couriers; DROP TABLE IF EXISTS products; DROP TABLE IF EXISTS categories; DROP TABLE IF EXISTS users; DROP TABLE IF EXISTS roles;
SET FOREIGN_KEY_CHECKS=1;
CREATE TABLE roles(id INT AUTO_INCREMENT PRIMARY KEY,name VARCHAR(40) NOT NULL UNIQUE);
CREATE TABLE users(id INT AUTO_INCREMENT PRIMARY KEY,login VARCHAR(50) NOT NULL UNIQUE,password VARCHAR(64) NOT NULL,full_name VARCHAR(120) NOT NULL,phone VARCHAR(24) NOT NULL,role_id INT NOT NULL,FOREIGN KEY(role_id) REFERENCES roles(id));
CREATE TABLE categories(id INT AUTO_INCREMENT PRIMARY KEY,name VARCHAR(60) NOT NULL UNIQUE);
CREATE TABLE products(id INT AUTO_INCREMENT PRIMARY KEY,category_id INT NOT NULL,name VARCHAR(120) NOT NULL,description VARCHAR(255) NOT NULL,price DECIMAL(10,2) NOT NULL,weight_grams INT NOT NULL,is_available BOOLEAN NOT NULL DEFAULT TRUE,FOREIGN KEY(category_id) REFERENCES categories(id));
CREATE TABLE couriers(id INT AUTO_INCREMENT PRIMARY KEY,full_name VARCHAR(120) NOT NULL,phone VARCHAR(24) NOT NULL,transport_type VARCHAR(40) NOT NULL,is_active BOOLEAN NOT NULL DEFAULT TRUE);
CREATE TABLE delivery_zones(id INT AUTO_INCREMENT PRIMARY KEY,district_name VARCHAR(100) NOT NULL,delivery_cost DECIMAL(10,2) NOT NULL,min_order_amount DECIMAL(10,2) NOT NULL);
CREATE TABLE order_statuses(id INT AUTO_INCREMENT PRIMARY KEY,name VARCHAR(40) NOT NULL UNIQUE);
CREATE TABLE orders(id INT AUTO_INCREMENT PRIMARY KEY,user_id INT NOT NULL,courier_id INT NULL,zone_id INT NOT NULL,status_id INT NOT NULL,delivery_address VARCHAR(255) NOT NULL,created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,total_amount DECIMAL(10,2) NOT NULL,comment VARCHAR(255) NOT NULL DEFAULT '',FOREIGN KEY(user_id) REFERENCES users(id),FOREIGN KEY(courier_id) REFERENCES couriers(id) ON DELETE SET NULL,FOREIGN KEY(zone_id) REFERENCES delivery_zones(id),FOREIGN KEY(status_id) REFERENCES order_statuses(id));
CREATE TABLE order_items(id INT AUTO_INCREMENT PRIMARY KEY,order_id INT NOT NULL,product_id INT NOT NULL,quantity INT NOT NULL,price_at_order DECIMAL(10,2) NOT NULL,FOREIGN KEY(order_id) REFERENCES orders(id) ON DELETE CASCADE,FOREIGN KEY(product_id) REFERENCES products(id));
CREATE TABLE reviews(id INT AUTO_INCREMENT PRIMARY KEY,order_id INT NOT NULL,user_id INT NOT NULL,rating TINYINT NOT NULL,comment VARCHAR(255) NOT NULL,created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,FOREIGN KEY(order_id) REFERENCES orders(id) ON DELETE CASCADE,FOREIGN KEY(user_id) REFERENCES users(id));
INSERT INTO roles(name) VALUES ('Админ'),('Пользователь');
INSERT INTO users(login,password,full_name,phone,role_id) VALUES
('admin',SHA2('admin123',256),'Александр Воронцов','+7-900-100-01-01',1),('user',SHA2('user123',256),'Мария Соколова','+7-900-100-01-02',2),('ivanov',SHA2('coffee3',256),'Екатерина Иванова','+7-900-100-01-03',2),('petrov',SHA2('coffee4',256),'Дмитрий Петров','+7-900-100-01-04',2),('smirnova',SHA2('coffee5',256),'Анна Смирнова','+7-900-100-01-05',2);
INSERT INTO categories(name) VALUES ('Кофе'),('Десерты'),('Выпечка'),('Завтраки'),('Напитки');
INSERT INTO products(category_id,name,description,price,weight_grams,is_available) VALUES
(1,'Капучино','Эспрессо с молочной пеной',220,250,1),(1,'Латте','Нежный кофе с молоком',250,300,1),(1,'Американо','Эспрессо и горячая вода',170,200,1),(1,'Раф ванильный','Сливочный кофе с ванилью',290,300,1),(1,'Флэт уайт','Двойной эспрессо с молоком',260,220,1),(2,'Чизкейк','Творожный десерт с ягодами',280,130,1),(2,'Медовик','Нежные медовые коржи',240,140,1),(3,'Круассан','Слоёная выпечка',160,90,1),(4,'Сырники','Со сметаной и ягодным соусом',320,220,1),(5,'Морс ягодный','Домашний ягодный морс',130,300,1);
INSERT INTO couriers(full_name,phone,transport_type,is_active) VALUES ('Илья Кузнецов','+7-900-200-01-01','Велосипед',1),('Ольга Морозова','+7-900-200-01-02','Пешком',1),('Павел Волков','+7-900-200-01-03','Автомобиль',1),('Елена Новикова','+7-900-200-01-04','Велосипед',1),('Роман Фёдоров','+7-900-200-01-05','Самокат',1);
INSERT INTO delivery_zones(district_name,delivery_cost,min_order_amount) VALUES ('Центральный',99,400),('Северный',149,500),('Южный',129,450),('Западный',179,600),('Восточный',159,500);
INSERT INTO order_statuses(name) VALUES ('Новый'),('Готовится'),('В пути'),('Доставлен'),('Отменён');
INSERT INTO orders(user_id,courier_id,zone_id,status_id,delivery_address,total_amount,comment) VALUES (2,NULL,1,1,'ул. Тёплая, д. 5, кв. 12',469,'Позвонить у подъезда'),(3,1,2,2,'пр-т Солнечный, д. 18',529,''),(4,2,3,3,'ул. Лесная, д. 7',439,'Без сахара'),(5,3,4,4,'ул. Речная, д. 21',639,'Оставить у двери'),(2,4,5,1,'ул. Парковая, д. 3',529,'');
INSERT INTO order_items(order_id,product_id,quantity,price_at_order) VALUES (1,1,1,220),(1,8,1,160),(2,2,1,250),(2,6,1,280),(3,3,2,170),(4,9,1,320),(4,10,1,130),(5,4,1,290),(5,7,1,240),(3,8,1,160);
INSERT INTO reviews(order_id,user_id,rating,comment) VALUES (1,2,5,'Кофе приехал горячим'),(2,3,4,'Вкусный завтрак'),(3,4,5,'Быстрая доставка'),(4,5,5,'Всё понравилось'),(5,2,4,'Хороший сервис');
