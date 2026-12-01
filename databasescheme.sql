-- Run on a NEW database. Existing tables are never dropped by this script.
-- XAMPP MariaDB 10.4.32 and MySQL 8.0.16+ enforce the CHECK constraints used here.
CREATE DATABASE IF NOT EXISTS musicfestival CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE musicfestival;

CREATE TABLE persons (
    person_id INT NOT NULL AUTO_INCREMENT,
    name VARCHAR(150) NOT NULL,
    telephone VARCHAR(30) NOT NULL,
    email VARCHAR(254) NOT NULL,
    role ENUM('Performer', 'Crew', 'Vendor') NOT NULL,
    PRIMARY KEY (person_id),
    UNIQUE KEY uq_person_email (email),
    UNIQUE KEY uq_person_role (person_id, role),
    CONSTRAINT chk_person_name CHECK (CHAR_LENGTH(TRIM(name)) > 0),
    CONSTRAINT chk_person_phone CHECK (CHAR_LENGTH(TRIM(telephone)) > 0),
    CONSTRAINT chk_person_email CHECK (CHAR_LENGTH(TRIM(email)) > 0)
) ENGINE=InnoDB;

-- Fixed role values and composite foreign keys prevent the wrong subtype for a person.
CREATE TABLE performers (
    person_id INT NOT NULL,
    role ENUM('Performer', 'Crew', 'Vendor') NOT NULL DEFAULT 'Performer',
    fee DECIMAL(10,2) NOT NULL,
    PRIMARY KEY (person_id),
    CONSTRAINT chk_performer_role CHECK (role = 'Performer'),
    CONSTRAINT chk_performer_fee CHECK (fee >= 0),
    CONSTRAINT fk_performer_person FOREIGN KEY (person_id, role)
        REFERENCES persons(person_id, role) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE crew (
    person_id INT NOT NULL,
    role ENUM('Performer', 'Crew', 'Vendor') NOT NULL DEFAULT 'Crew',
    hourly_rate DECIMAL(10,2) NOT NULL,
    employment_type ENUM('FullTime', 'PartTime') NOT NULL,
    weekly_hours INT NOT NULL,
    PRIMARY KEY (person_id),
    CONSTRAINT chk_crew_role CHECK (role = 'Crew'),
    CONSTRAINT chk_crew_rate CHECK (hourly_rate >= 0),
    CONSTRAINT chk_crew_hours CHECK (
        (employment_type = 'FullTime' AND weekly_hours BETWEEN 25 AND 40) OR
        (employment_type = 'PartTime' AND weekly_hours BETWEEN 1 AND 24)),
    CONSTRAINT fk_crew_person FOREIGN KEY (person_id, role)
        REFERENCES persons(person_id, role) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE vendors (
    person_id INT NOT NULL,
    role ENUM('Performer', 'Crew', 'Vendor') NOT NULL DEFAULT 'Vendor',
    vendor_name VARCHAR(150) NOT NULL,
    PRIMARY KEY (person_id),
    CONSTRAINT chk_vendor_role CHECK (role = 'Vendor'),
    CONSTRAINT chk_vendor_name CHECK (CHAR_LENGTH(TRIM(vendor_name)) > 0),
    CONSTRAINT fk_vendor_person FOREIGN KEY (person_id, role)
        REFERENCES persons(person_id, role) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE genres (
    genre_id INT NOT NULL AUTO_INCREMENT,
    name VARCHAR(50) NOT NULL,
    PRIMARY KEY (genre_id),
    UNIQUE KEY uq_genre_name (name)
) ENGINE=InnoDB;

CREATE TABLE performer_genres (
    person_id INT NOT NULL,
    genre_id INT NOT NULL,
    PRIMARY KEY (person_id, genre_id),
    CONSTRAINT fk_pg_performer FOREIGN KEY (person_id)
        REFERENCES performers(person_id) ON DELETE CASCADE,
    CONSTRAINT fk_pg_genre FOREIGN KEY (genre_id) REFERENCES genres(genre_id)
) ENGINE=InnoDB;

CREATE TABLE product_categories (
    category_id INT NOT NULL AUTO_INCREMENT,
    name VARCHAR(50) NOT NULL,
    PRIMARY KEY (category_id),
    UNIQUE KEY uq_category_name (name)
) ENGINE=InnoDB;

CREATE TABLE vendor_categories (
    person_id INT NOT NULL,
    category_id INT NOT NULL,
    PRIMARY KEY (person_id, category_id),
    CONSTRAINT fk_vc_vendor FOREIGN KEY (person_id)
        REFERENCES vendors(person_id) ON DELETE CASCADE,
    CONSTRAINT fk_vc_category FOREIGN KEY (category_id) REFERENCES product_categories(category_id)
) ENGINE=InnoDB;

-- Options belong to setup, so adding people works even without the demonstration data.
INSERT INTO genres (name) VALUES ('Pop'), ('Rock'), ('Jazz'), ('EDM'), ('Hip Hop'), ('Classical');
INSERT INTO product_categories (name)
VALUES ('Food'), ('Drinks'), ('Clothing'), ('Accessories'), ('Souvenirs'), ('Music');
