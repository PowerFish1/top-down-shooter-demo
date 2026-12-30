using Powerfish.MapManagement.Data;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Powerfish.DataStoringSystem
{
    public class BinarySaveService : ISaveDataService
    {
        private string SavePath => Path.Combine(Application.persistentDataPath, "scoredata.dat");
        private string ChecksumPath => Path.Combine(Application.persistentDataPath, "scoredata.chk");

        // Fixed encryption key - exactly 16 bytes (128 bits) for AES
        private readonly byte[] encryptionKey = new byte[16]; // Initialize with fixed size

        public BinarySaveService()
        {
            // Initialize the key with a consistent value
            // Option 1: Use a hash to get a fixed-size key from any string
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes("PowerfishGame2024!"));
                // Take first 16 bytes of the hash for AES-128
                System.Array.Copy(hash, 0, encryptionKey, 0, 16);
            }

            // Option 2 (Alternative): Use a fixed-length key directly
            // encryptionKey = new byte[] { 
            //     0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 
            //     0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F, 0x10 
            // };
        }

        public void SaveScoreData(ScoreData scoreData)
        {
            var collection = LoadAllScores();
            var existingScore = collection.GetOrCreateScore(scoreData.LevelId);

            // Update existing data
            existingScore.CurrentScore = scoreData.CurrentScore;
            existingScore.IsCompleted = scoreData.IsCompleted;
            existingScore.UpdateHighScore(scoreData.CurrentScore, scoreData.CompletionTime);

            SaveAllScores(collection);
        }

        public ScoreData LoadScoreData(string levelId)
        {
            var collection = LoadAllScores();
            return collection.GetOrCreateScore(levelId);
        }

        public void SaveAllScores(ScoreCollection collection)
        {
            try
            {
                // Convert to binary data
                byte[] binaryData = SerializeToBinary(collection);

                // Encrypt the data
                byte[] encryptedData = EncryptData(binaryData);

                // Save encrypted data
                File.WriteAllBytes(SavePath, encryptedData);

                // Create and save checksum for integrity verification
                string checksum = CreateChecksum(encryptedData);
                File.WriteAllText(ChecksumPath, checksum);

                // Debug.Log($"Scores saved securely to: {SavePath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to save scores: {e.Message}");
            }
        }

        public ScoreCollection LoadAllScores()
        {
            try
            {
                if (File.Exists(SavePath) && File.Exists(ChecksumPath))
                {
                    // Load encrypted data
                    byte[] encryptedData = File.ReadAllBytes(SavePath);

                    // Verify data integrity
                    string storedChecksum = File.ReadAllText(ChecksumPath);
                    string currentChecksum = CreateChecksum(encryptedData);

                    if (storedChecksum != currentChecksum)
                    {
                        Debug.LogWarning("Save file integrity check failed. Data may be corrupted.");
                        return new ScoreCollection();
                    }

                    // Decrypt the data
                    byte[] decryptedData = DecryptData(encryptedData);

                    // Deserialize from binary
                    ScoreCollection collection = DeserializeFromBinary(decryptedData);
                    return collection ?? new ScoreCollection();
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load scores: {e.Message}");
            }

            return new ScoreCollection();
        }

        private byte[] SerializeToBinary(ScoreCollection collection)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(stream, collection);
                return stream.ToArray();
            }
        }

        private ScoreCollection DeserializeFromBinary(byte[] data)
        {
            using (MemoryStream stream = new MemoryStream(data))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return (ScoreCollection)formatter.Deserialize(stream);
            }
        }

        private byte[] EncryptData(byte[] data)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = encryptionKey;
                aes.GenerateIV();

                using (MemoryStream output = new MemoryStream())
                {
                    // Write IV at the beginning
                    output.Write(aes.IV, 0, aes.IV.Length);

                    using (CryptoStream cryptoStream = new CryptoStream(output, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(data, 0, data.Length);
                        cryptoStream.FlushFinalBlock();
                    }

                    return output.ToArray();
                }
            }
        }

        private byte[] DecryptData(byte[] encryptedData)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = encryptionKey;

                // Extract IV from the beginning
                byte[] iv = new byte[aes.IV.Length];
                System.Array.Copy(encryptedData, 0, iv, 0, iv.Length);
                aes.IV = iv;

                using (MemoryStream input = new MemoryStream(encryptedData, iv.Length, encryptedData.Length - iv.Length))
                using (CryptoStream cryptoStream = new CryptoStream(input, aes.CreateDecryptor(), CryptoStreamMode.Read))
                using (MemoryStream output = new MemoryStream())
                {
                    cryptoStream.CopyTo(output);
                    return output.ToArray();
                }
            }
        }

        private string CreateChecksum(byte[] data)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(data);
                return System.Convert.ToBase64String(hash);
            }
        }

        // Utility method to check if save file exists and is valid
        public bool HasValidSaveFile()
        {
            if (!File.Exists(SavePath) || !File.Exists(ChecksumPath))
                return false;

            try
            {
                byte[] encryptedData = File.ReadAllBytes(SavePath);
                string storedChecksum = File.ReadAllText(ChecksumPath);
                string currentChecksum = CreateChecksum(encryptedData);

                return storedChecksum == currentChecksum;
            }
            catch
            {
                return false;
            }
        }

        // Utility method to delete save files (for reset functionality)
        public void DeleteSaveFiles()
        {
            try
            {
                if (File.Exists(SavePath))
                    File.Delete(SavePath);

                if (File.Exists(ChecksumPath))
                    File.Delete(ChecksumPath);

                Debug.Log("Save files deleted successfully.");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to delete save files: {e.Message}");
            }
        }
    }
}
