using Npgsql;
using UniVerse.Web.Models;

namespace UniVerse.Web.Data;

public class LookupRepository
{
    private readonly DbConnectionFactory _db;

    public LookupRepository(DbConnectionFactory db) => _db = db;

    public async Task<List<CityItem>> GetCitiesAsync()
    {
        var list = new List<CityItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = "SELECT city_id, plate_code, city_name, region_name FROM cities ORDER BY city_name;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new CityItem(
                reader.GetInt16(0),
                reader.GetInt16(1),
                reader.GetString(2),
                reader.GetString(3)));
        }
        return list;
    }

    public async Task<List<UniversityItem>> GetUniversitiesAsync()
    {
        var list = new List<UniversityItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT u.university_id, u.city_id, c.city_name, u.university_name,
                   u.university_type, u.email_domain, u.founded_year, u.is_active
            FROM universities u
            JOIN cities c ON c.city_id = u.city_id
            ORDER BY u.university_name;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new UniversityItem(
                reader.GetInt32(0),
                reader.GetInt16(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetInt16(6),
                reader.GetBoolean(7)));
        }
        return list;
    }

    public async Task<List<DepartmentOptionItem>> GetDepartmentsAsync()
    {
        var list = new List<DepartmentOptionItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT d.department_id, u.university_id, u.university_name, c.city_name,
                   d.faculty_name, d.department_name, d.degree_level, u.email_domain
            FROM departments d
            JOIN universities u ON u.university_id = d.university_id
            JOIN cities c ON c.city_id = u.city_id
            WHERE d.is_active = TRUE AND u.is_active = TRUE
            ORDER BY u.university_name, d.department_name;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new DepartmentOptionItem(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetString(6),
                reader.GetString(7)));
        }
        return list;
    }

    public async Task<List<CategoryItem>> GetCategoriesAsync()
    {
        var list = new List<CategoryItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT c.category_id, c.parent_category_id, pc.category_name,
                   c.category_name, c.slug, c.icon_name, c.description, c.display_order
            FROM categories c
            LEFT JOIN categories pc ON pc.category_id = c.parent_category_id
            WHERE c.is_active = TRUE
            ORDER BY c.display_order, c.category_name;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new CategoryItem(
                reader.GetInt16(0),
                reader.IsDBNull(1) ? null : reader.GetInt16(1),
                reader.IsDBNull(2) ? null : reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.IsDBNull(5) ? null : reader.GetString(5),
                reader.IsDBNull(6) ? null : reader.GetString(6),
                reader.GetInt16(7)));
        }
        return list;
    }

    public async Task<List<BadgeItem>> GetAllBadgesAsync()
    {
        var list = new List<BadgeItem>();
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            SELECT badge_id, badge_code, badge_name, badge_tier, min_reputation, description
            FROM badges
            ORDER BY min_reputation ASC;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        await using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            list.Add(new BadgeItem(
                reader.GetInt16(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetString(5),
                null));
        }
        return list;
    }

    // -------------------------------------------------------------------------
    // ADMIN CRUD: Üniversite, Bölüm ve Kategori Ekleme / Güncelleme / Silme
    // -------------------------------------------------------------------------

    public async Task AddUniversityAsync(short cityId, string name, string type, string emailDomain, short? foundedYear)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            INSERT INTO universities (city_id, university_name, university_type, email_domain, founded_year)
            VALUES (@cityId, @name, @type, @domain, @year);";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("cityId", cityId);
        cmd.Parameters.AddWithValue("name", name.Trim());
        cmd.Parameters.AddWithValue("type", type);
        cmd.Parameters.AddWithValue("domain", emailDomain.Trim().ToLowerInvariant());
        cmd.Parameters.AddWithValue("year", (object?)foundedYear ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateUniversityAsync(int universityId, string name, string type, string emailDomain)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            UPDATE universities
            SET university_name = @name, university_type = @type, email_domain = @domain
            WHERE university_id = @id;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", universityId);
        cmd.Parameters.AddWithValue("name", name.Trim());
        cmd.Parameters.AddWithValue("type", type);
        cmd.Parameters.AddWithValue("domain", emailDomain.Trim().ToLowerInvariant());
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteUniversityAsync(int universityId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand("DELETE FROM universities WHERE university_id = @id;", conn);
        cmd.Parameters.AddWithValue("id", universityId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AddDepartmentAsync(int universityId, string facultyName, string departmentName, string degreeLevel)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            INSERT INTO departments (university_id, faculty_name, department_name, degree_level)
            VALUES (@uId, @faculty, @dept, @deg);";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("uId", universityId);
        cmd.Parameters.AddWithValue("faculty", facultyName.Trim());
        cmd.Parameters.AddWithValue("dept", departmentName.Trim());
        cmd.Parameters.AddWithValue("deg", degreeLevel);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteDepartmentAsync(int departmentId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand("DELETE FROM departments WHERE department_id = @id;", conn);
        cmd.Parameters.AddWithValue("id", departmentId);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AddCategoryAsync(short? parentId, string name, string slug, string? description, short displayOrder)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            INSERT INTO categories (parent_category_id, category_name, slug, icon_name, description, display_order)
            VALUES (@pId, @name, @slug, 'bi-tag', @desc, @ord);";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("pId", (object?)parentId ?? DBNull.Value);
        cmd.Parameters.AddWithValue("name", name.Trim());
        cmd.Parameters.AddWithValue("slug", slug.Trim().ToLowerInvariant());
        cmd.Parameters.AddWithValue("desc", (object?)description?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("ord", displayOrder);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task UpdateCategoryAsync(short categoryId, string name, string? description, short displayOrder)
    {
        await using var conn = await _db.OpenConnectionAsync();
        const string sql = @"
            UPDATE categories
            SET category_name = @name, description = @desc, display_order = @ord
            WHERE category_id = @id;";
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", categoryId);
        cmd.Parameters.AddWithValue("name", name.Trim());
        cmd.Parameters.AddWithValue("desc", (object?)description?.Trim() ?? DBNull.Value);
        cmd.Parameters.AddWithValue("ord", displayOrder);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task DeleteCategoryAsync(short categoryId)
    {
        await using var conn = await _db.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand("DELETE FROM categories WHERE category_id = @id;", conn);
        cmd.Parameters.AddWithValue("id", categoryId);
        await cmd.ExecuteNonQueryAsync();
    }
}
