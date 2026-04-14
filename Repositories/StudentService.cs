using demoDotNet.Models;
using MongoDB.Driver;

namespace demoDotNet.Repositories;

public class StudentService
{
    private readonly IMongoCollection<Student> _studentsCollection;

    public StudentService(IConfiguration configuration)
    {
        var connectionString = configuration.GetSection("MongoDb")["ConnectionString"]
            ?? throw new InvalidOperationException("MongoDb:ConnectionString is missing.");
        var databaseName = configuration.GetSection("MongoDb")["DatabaseName"]
            ?? throw new InvalidOperationException("MongoDb:DatabaseName is missing.");
        var collectionName = configuration.GetSection("MongoDb")["CollectionName"]
            ?? throw new InvalidOperationException("MongoDb:CollectionName is missing.");

        var mongoClient = new MongoClient(connectionString);
        var mongoDatabase = mongoClient.GetDatabase(databaseName);
        _studentsCollection = mongoDatabase.GetCollection<Student>(collectionName);
    }

    public async Task<List<Student>> GetAllAsync() =>
        await _studentsCollection.Find(_ => true).ToListAsync();

    public async Task<Student?> GetByIdAsync(string id) =>
        await _studentsCollection.Find(x => x.Id == id).FirstOrDefaultAsync();

    public async Task<string> CreateAsync(Student student)
    {
        await _studentsCollection.InsertOneAsync(student);

        // MongoDB should set the generated ObjectId back onto `student.Id`.
        if (string.IsNullOrWhiteSpace(student.Id))
        {
            throw new InvalidOperationException("Student was created but `Id` was not populated.");
        }

        return student.Id;
    }

    public async Task UpdateAsync(string id, Student student) =>
        await _studentsCollection.ReplaceOneAsync(x => x.Id == id, student);

    public async Task DeleteAsync(string id) =>
        await _studentsCollection.DeleteOneAsync(x => x.Id == id);
}
