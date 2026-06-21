CREATE TABLE supplier (
	id serial PRIMARY KEY,
	name_supplier varchar(255)
)

CREATE TABLE producer (
	id serial PRIMARY KEY,
	name_producer varchar(255)
)

CREATE TABLE category (
	id serial PRIMARY KEY,
	name_category varchar(255)
)

CREATE TABLE goods_name (
	id serial PRIMARY KEY,
	name_product varchar(255)
)

CREATE TABLE unit (
	id serial PRIMARY KEY,
	name_unit varchar(50)
)

CREATE TABLE product (
	article varchar(255) PRIMARY KEY,
	name_product_id int,
	unit_id int,
	price numeric(10,2),
	supplier_id int,
	producer_id int,
	category_id int,
	discount int,
	remains int,
	description varchar(1000),
	image bytea,
	FOREIGN KEY(supplier_id) REFERENCES supplier(id),
	FOREIGN KEY(producer_id) REFERENCES producer(id),
	FOREIGN KEY(category_id) REFERENCES category(id),
	FOREIGN KEY (name_product_id) REFERENCES goods_name(id),
	FOREIGN KEY (unit_id) REFERENCES unit(id)
)

CREATE TABLE roles (
	id serial PRIMARY KEY,
	name_role varchar(200)
)

CREATE TABLE users(
	id serial PRIMARY KEY,
	FIO varchar(255),
	role_id int,
	login varchar(255),
	password_user varchar(255),
	FOREIGN KEY(role_id) REFERENCES roles(id)
)

CREATE TABLE pick_up_point(
	id serial PRIMARY KEY,
	adress varchar(255)
)

CREATE TABLE status (
	id serial PRIMARY KEY,
	status_name varchar(100)
)

CREATE TABLE orders (
	id serial PRIMARY KEY,
	date_creation date,
	date_delivery date,
	pick_up_point_id int,
	user_id int,
	special_code int,
	status_id int,
	FOREIGN KEY(pick_up_point_id) REFERENCES pick_up_point(id),
	FOREIGN KEY(user_id) REFERENCES users(id),
	FOREIGN KEY(status_id) REFERENCES status(id)
	
)

CREATE TABLE order_item (
	id serial PRIMARY KEY,
	product_id varchar(255),
	order_id int,
	quantity int,
	FOREIGN KEY(product_id) REFERENCES product(article),
	FOREIGN KEY(order_id) REFERENCES orders(id)
)

ALTER TABLE product DROP COLUMN image;
ALTER TABLE product ADD COLUMN image_path varchar(500);
