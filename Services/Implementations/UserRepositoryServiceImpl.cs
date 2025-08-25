using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using WebApplication10.Data.Entities;

namespace WebApplication10.Services.Implementations
{
    public class UserRepositoryServiceImpl : IUserRepositoryService
    {
        private readonly IDbConnection _connection;

        public UserRepositoryServiceImpl(IDbConnection connection)
        {
            _connection = connection;
        }
#pragma warning disable CS8603
        public async Task<User> Authenticate(string username, string password)
        {
            var user = await _connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM Users WHERE Username=@Username",
                new { Username = username });

            if (user != null && VerifyPassword(password, user.Salt, user.PasswordHash))
            {
                return user;
            }
            else
            {
                return null;
            }
        }
#pragma warning disable CS8603

        private bool VerifyPassword(string plainTextPassword, byte[] salt, byte[] storedHash)
        {
            byte[] inputHash = HashPassword(Encoding.UTF8.GetBytes(plainTextPassword), salt);
            return Enumerable.SequenceEqual(inputHash, storedHash); // Проверка совпадения хэшей
        }

        private bool VerifyPassword(string plainTextPassword, byte[] hashedPassword)
        {
            using (var hmac = new HMACSHA512(hashedPassword))
            {
                var computedHash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(plainTextPassword));

                for (int i = 0; i < computedHash.Length; i++)
                    if (computedHash[i] != hashedPassword[i]) return false;

                return true;
            }
        }

        public async Task RegisterUser(User newUser)
        {
            if (newUser.Password is null)
                throw new ArgumentException("Пароль не может быть нулевым.", nameof(newUser.Password));
            byte[] salt = GenerateSalt(); // Генерация случайной соли
            byte[] hash = HashPassword(Encoding.UTF8.GetBytes(newUser.Password), salt); // Используем поле Password, а не PasswordHash

            var sqlInsert = @"INSERT INTO Users (Username, Email, Salt, PasswordHash, CreatedAt) 
                  VALUES (@Username, @Email, @Salt, @PasswordHash, GETDATE());";

            await _connection.ExecuteAsync(sqlInsert, new
            {
                Username = newUser.Username,
                Email = newUser.Email,
                Salt = salt, // Сохраняем соль в БД
                PasswordHash = hash // Сохраняем хэш пароля
            });
        }

        private byte[] HashPassword(byte[] password, byte[] salt)
        {
            using (HMACSHA512 hmac = new HMACSHA512(salt))
            {
                return hmac.ComputeHash(password);
            }
        }

        private byte[] GenerateSalt()
        {
            byte[] salt = new byte[128 / 8];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }
    }
}