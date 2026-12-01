-- Import ONCE after databasescheme.sql into an empty festival database.
-- Contains 2 performers x 2 genres, 2 crew, and 2 vendors x 3 categories.
USE musicfestival;
START TRANSACTION;
INSERT INTO persons (person_id, name, telephone, email, role) VALUES
(1, 'Alice Nguyen', '0901234567', 'alice@example.com', 'Performer'),
(2, 'Ben Tran', '+84901234568', 'ben@example.com', 'Performer'),
(3, 'Chi Le', '0901234569', 'chi@example.com', 'Crew'),
(4, 'David Pham', '0901234570', 'david@example.com', 'Crew'),
(5, 'Emma Vo', '0901234571', 'emma@example.com', 'Vendor'),
(6, 'Frank Do', '0901234572', 'frank@example.com', 'Vendor');
INSERT INTO performers (person_id, fee) VALUES (1, 1500.00), (2, 2000.00);
INSERT INTO performer_genres (person_id, genre_id) VALUES (1, 1), (1, 2), (2, 3), (2, 4);
INSERT INTO crew (person_id, hourly_rate, employment_type, weekly_hours)
VALUES (3, 25.00, 'FullTime', 40), (4, 18.50, 'PartTime', 24);
INSERT INTO vendors (person_id, vendor_name) VALUES (5, 'Festival Kitchen'), (6, 'Festival Gifts');
INSERT INTO vendor_categories (person_id, category_id)
VALUES (5, 1), (5, 2), (5, 5), (6, 3), (6, 4), (6, 5);
COMMIT;
