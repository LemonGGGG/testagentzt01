-- demo_schema.sql
CREATE DATABASE IF NOT EXISTS demo_agent_db CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci;
USE demo_agent_db;

CREATE TABLE products (
  product_id BIGINT PRIMARY KEY AUTO_INCREMENT,
  sku VARCHAR(64),
  name VARCHAR(255),
  category VARCHAR(128)
);

CREATE TABLE customers (
  customer_id BIGINT PRIMARY KEY AUTO_INCREMENT,
  name VARCHAR(255),
  tier VARCHAR(64),
  signup_date DATE
);

CREATE TABLE orders (
  order_id BIGINT PRIMARY KEY AUTO_INCREMENT,
  customer_id BIGINT,
  order_date DATE,
  order_status VARCHAR(64),
  total_amount DECIMAL(14,2),
  currency VARCHAR(16),
  FOREIGN KEY (customer_id) REFERENCES customers(customer_id)
);

CREATE TABLE order_items (
  item_id BIGINT PRIMARY KEY AUTO_INCREMENT,
  order_id BIGINT,
  product_id BIGINT,
  qty INT,
  unit_price DECIMAL(12,2),
  item_total DECIMAL(14,2),
  FOREIGN KEY (order_id) REFERENCES orders(order_id),
  FOREIGN KEY (product_id) REFERENCES products(product_id)
);

CREATE TABLE inventory (
  product_id BIGINT,
  warehouse_id BIGINT,
  on_hand INT,
  reserved INT,
  safety_stock INT
);

CREATE TABLE refunds (
  refund_id BIGINT PRIMARY KEY AUTO_INCREMENT,
  order_id BIGINT,
  refund_amount DECIMAL(14,2),
  refund_date DATE,
  reason VARCHAR(255),
  FOREIGN KEY(order_id) REFERENCES orders(order_id)
);

/* Insert a few sample rows */
INSERT INTO products (sku, name, category) VALUES ('SKU-1','Product A','A'),('SKU-2','Product B','B');
INSERT INTO customers (name, tier, signup_date) VALUES ('Alice','Gold','2023-01-10'),('Bob','Silver','2024-02-05');
INSERT INTO orders (customer_id, order_date, order_status, total_amount, currency) VALUES (1,'2026-06-10','completed',1000,'CNY'),(2,'2026-05-15','completed',500,'CNY');
INSERT INTO order_items (order_id, product_id, qty, unit_price, item_total) VALUES (1,1,2,250,500),(1,2,1,500,500),(2,2,1,500,500);
INSERT INTO refunds (order_id, refund_amount, refund_date, reason) VALUES (1,50,'2026-06-12','product defect');
