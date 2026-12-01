using MusicLibraryManagement.Model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace MusicFestivalManagement
{
    // read and save festival records in the database
    internal class MySqlFestivalRepository : IFestivalRepository
    {
        private string connectionString;

        // read person and role details without repeating rows
        private const string BaseSelectSql =
            @"SELECT p.person_id, p.name, p.telephone, p.email, p.role,
                     f.fee, c.hourly_rate, c.employment_type, c.weekly_hours, v.vendor_name
              FROM persons p
              LEFT JOIN performers f ON f.person_id = p.person_id
              LEFT JOIN crew c ON c.person_id = p.person_id
              LEFT JOIN vendors v ON v.person_id = p.person_id";

        // check and store the connection settings
        public MySqlFestivalRepository(string connectionString)
        {

            MySqlConnectionStringBuilder settings = new MySqlConnectionStringBuilder(connectionString);
            this.connectionString = settings.ConnectionString;
        }

        // create a database connection
        private MySqlConnection CreateConnection()
        {
            return new MySqlConnection(connectionString);
        }

        // add a person and return the saved id
        public int Add(Person person)
        {
            return Save(person, true);
        }

        // update a person if the id exists
        public bool Update(Person person)
        {
            return Save(person, false) > 0;
        }

        // save all related records together or undo the changes if saving fails
        private int Save(Person person, bool adding)
        {
            try
            {
                using (MySqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction())
                    {
                        int personID = person.PersonID;
                        if (!adding)
                        {
                            using (MySqlCommand cmd = new MySqlCommand(
                                "SELECT role FROM persons WHERE person_id = @id FOR UPDATE", conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", personID);
                                object role = cmd.ExecuteScalar();
                                if (role == null)
                                {
                                    return 0;
                                }
                                if (Convert.ToString(role) != person.Role)
                                {
                                    throw new RepositoryException("The stored role changed. Reload the record.");
                                }
                            }
                        }

                        using (MySqlCommand cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            if (adding)
                            {
                                cmd.CommandText = @"INSERT INTO persons (name, telephone, email, role)
                                                    VALUES (@name, @phone, @email, @role)";
                            }
                            else
                            {
                                cmd.CommandText = @"UPDATE persons SET name = @name,
                                                    telephone = @phone, email = @email
                                                    WHERE person_id = @id";
                                cmd.Parameters.AddWithValue("@id", personID);
                            }
                            cmd.Parameters.AddWithValue("@name", person.Name);
                            cmd.Parameters.AddWithValue("@phone", person.PhoneNumber);
                            cmd.Parameters.AddWithValue("@email", person.Email);
                            cmd.Parameters.AddWithValue("@role", person.Role);
                            cmd.ExecuteNonQuery();
                            if (adding)
                            {
                                personID = checked((int)cmd.LastInsertedId);
                            }
                        }

                        SaveDetails(conn, tx, person, personID, adding);
                        tx.Commit();
                        return personID;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw TranslateError(ex);
            }
        }

        // save the details for each role
        private void SaveDetails(MySqlConnection conn, MySqlTransaction tx,
                                 Person person, int personID, bool adding)
        {
            using (MySqlCommand cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.Parameters.AddWithValue("@id", personID);
                if (person is Performer)
                {
                    Performer performer = (Performer)person;
                    if (adding)
                    {
                        cmd.CommandText = "INSERT INTO performers (person_id, fee) VALUES (@id, @fee)";
                    }
                    else
                    {
                        cmd.CommandText = "UPDATE performers SET fee = @fee WHERE person_id = @id";
                    }
                    cmd.Parameters.AddWithValue("@fee", performer.Fee);
                    cmd.ExecuteNonQuery();
                    SaveLinks(conn, tx, personID, performer.Genres, true);
                }
                else if (person is Crew)
                {
                    Crew crew = (Crew)person;
                    if (adding)
                    {
                        cmd.CommandText = @"INSERT INTO crew
                            (person_id, hourly_rate, employment_type, weekly_hours)
                            VALUES (@id, @rate, @type, @hours)";
                    }
                    else
                    {
                        cmd.CommandText = @"UPDATE crew SET hourly_rate = @rate,
                            employment_type = @type, weekly_hours = @hours WHERE person_id = @id";
                    }
                    cmd.Parameters.AddWithValue("@rate", crew.HourRate);
                    cmd.Parameters.AddWithValue("@type", crew.EmploymentType);
                    cmd.Parameters.AddWithValue("@hours", crew.WeeklyHours);
                    cmd.ExecuteNonQuery();
                }
                else if (person is Vendor)
                {
                    Vendor vendor = (Vendor)person;
                    if (adding)
                    {
                        cmd.CommandText = "INSERT INTO vendors (person_id, vendor_name) VALUES (@id, @name)";
                    }
                    else
                    {
                        cmd.CommandText = "UPDATE vendors SET vendor_name = @name WHERE person_id = @id";
                    }
                    cmd.Parameters.AddWithValue("@name", vendor.VendorName);
                    cmd.ExecuteNonQuery();
                    SaveLinks(conn, tx, personID, vendor.Categories, false);
                }
                else
                {
                    throw new RepositoryException("Unsupported record type. No changes were saved.");
                }
            }
        }

        // replace the genre or category links in the same transaction
        private void SaveLinks(MySqlConnection conn, MySqlTransaction tx,
                               int personID, List<string> values, bool performer)
        {
            string deleteSql;
            string insertSql;
            if (performer)
            {
                deleteSql = "DELETE FROM performer_genres WHERE person_id = @id";
                insertSql = @"INSERT INTO performer_genres (person_id, genre_id)
                              SELECT @id, genre_id FROM genres WHERE name = @name";
            }
            else
            {
                deleteSql = "DELETE FROM vendor_categories WHERE person_id = @id";
                insertSql = @"INSERT INTO vendor_categories (person_id, category_id)
                              SELECT @id, category_id FROM product_categories WHERE name = @name";
            }
            using (MySqlCommand cmd = new MySqlCommand(deleteSql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@id", personID);
                cmd.ExecuteNonQuery();
            }
            for (int i = 0; i < values.Count; i++)
            {
                using (MySqlCommand cmd = new MySqlCommand(insertSql, conn, tx))
                {
                    cmd.Parameters.AddWithValue("@id", personID);
                    cmd.Parameters.AddWithValue("@name", values[i]);
                    if (cmd.ExecuteNonQuery() != 1)
                    {
                        throw new RepositoryException("A selected option is unavailable. No changes were saved.");
                    }
                }
            }
        }

        // check if another person has the same email
        public bool EmailExists(string email, int excludedPersonID)
        {
            try
            {
                using (MySqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand(
                        "SELECT COUNT(*) FROM persons WHERE email = @email AND person_id <> @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@id", excludedPersonID);
                        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw TranslateError(ex);
            }
        }

        // delete a person and all related records
        public bool Delete(int personID)
        {
            try
            {
                using (MySqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM persons WHERE person_id = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", personID);

                        return cmd.ExecuteNonQuery() == 1;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw TranslateError(ex);
            }
        }

        // read all people
        public List<Person> GetAll()
        {
            return ReadPeople(null, 0);
        }

        // read people by role
        public List<Person> GetByRole(string role)
        {
            return ReadPeople(role, 0);
        }

        // find a person by id or return null
        public Person FindByID(int personID)
        {
            List<Person> people = ReadPeople(null, personID);
            if (people.Count == 0)
            {
                return null;
            }
            return people[0];
        }

        // read people and their selections from the same database snapshot
        private List<Person> ReadPeople(string role, int personID)
        {
            try
            {
                using (MySqlConnection conn = CreateConnection())
                {
                    conn.Open();
                    using (MySqlTransaction tx = conn.BeginTransaction(IsolationLevel.RepeatableRead))
                    {
                        Dictionary<int, List<string>> genres = ReadLinks(conn, tx, true, role, personID);
                        Dictionary<int, List<string>> categories = ReadLinks(conn, tx, false, role, personID);
                        List<Person> people = new List<Person>();
                        using (MySqlCommand cmd = new MySqlCommand(BaseSelectSql +
                            " WHERE (@role IS NULL OR p.role = @role) AND (@id = 0 OR p.person_id = @id) ORDER BY p.person_id", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@role", (object)role ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@id", personID);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    people.Add(MapRowToPerson(reader, genres, categories));
                                }
                            }
                        }
                        tx.Commit();
                        return people;
                    }
                }
            }
            catch (MySqlException ex)
            {
                throw TranslateError(ex);
            }
            catch (ArgumentException)
            {
                throw new RepositoryException("Stored data is invalid. Check the database setup and constraints.");
            }
        }

        // group genres or categories by person id
        private Dictionary<int, List<string>> ReadLinks(MySqlConnection conn, MySqlTransaction tx,
                                                        bool performer, string role, int personID)
        {
            string sql;
            if (performer)
            {
                sql = @"SELECT l.person_id, g.name FROM performer_genres l
                        JOIN genres g ON g.genre_id = l.genre_id";
            }
            else
            {
                sql = @"SELECT l.person_id, g.name FROM vendor_categories l
                        JOIN product_categories g ON g.category_id = l.category_id";
            }
            sql += @" JOIN persons p ON p.person_id = l.person_id
                      WHERE (@role IS NULL OR p.role = @role) AND (@id = 0 OR p.person_id = @id)
                      ORDER BY l.person_id, g.name";
            Dictionary<int, List<string>> result = new Dictionary<int, List<string>>();
            using (MySqlCommand cmd = new MySqlCommand(sql, conn, tx))
            {
                cmd.Parameters.AddWithValue("@role", (object)role ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", personID);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.GetInt32("person_id");
                        if (!result.ContainsKey(id))
                        {
                            result.Add(id, new List<string>());
                        }
                        result[id].Add(reader.GetString("name"));
                    }
                }
            }
            return result;
        }

        // create the correct person object from a database row
        private Person MapRowToPerson(MySqlDataReader reader, Dictionary<int, List<string>> genres,
                                      Dictionary<int, List<string>> categories)
        {
            int id = reader.GetInt32("person_id");
            string name = reader.GetString("name");
            string phone = reader.GetString("telephone");
            string email = reader.GetString("email");
            string role = reader.GetString("role");
            if (role == "Performer" && genres.ContainsKey(id))
            {
                return new Performer(id, name, phone, email, reader.GetDecimal("fee"), genres[id]);
            }
            if (role == "Crew")
            {
                return new Crew(id, name, phone, email, reader.GetDecimal("hourly_rate"),
                                reader.GetString("employment_type"), reader.GetInt32("weekly_hours"));
            }
            if (role == "Vendor" && categories.ContainsKey(id))
            {
                return new Vendor(id, name, phone, email, reader.GetString("vendor_name"), categories[id]);
            }
            throw new RepositoryException("Stored role details are incomplete. Check the database setup.");
        }

        // turn database errors into safe messages
        private RepositoryException TranslateError(MySqlException error)
        {
            if (error.Number == 1062)
            {
                return new RepositoryException("Email already exists or a unique value was duplicated. No changes were saved.");
            }

            return new RepositoryException("Database operation failed. Check XAMPP MySQL, connection settings and SQL setup; then retry.");
        }
    }
}
