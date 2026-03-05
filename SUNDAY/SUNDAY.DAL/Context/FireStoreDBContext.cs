using Google.Cloud.Firestore;

namespace SUNDAY.DAL.Context
{

    public class FireStoreDBContext
    {
        public FirestoreDb _firestoreDb { get; }

        public FireStoreDBContext(FirestoreDb firestoreDb)
        {
            _firestoreDb = firestoreDb;
        }

        /// <summary>
        /// Method that are needed to store document into firestore database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        public async Task<WriteResult?> CreateAsync<T>(string collectionName, T document)
        {
            var collection = _firestoreDb.Collection(collectionName).Document(document?.GetType()?.GetProperty("Id")?.GetValue(document)?.ToString());
            return await collection.SetAsync(document);
        }

        /// <summary>
        /// Method that are needed to update document into firestore database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <param name="document"></param>
        /// <returns></returns>
        public async Task<WriteResult?> UpdateAsync<T>(string collectionName, T document)
        {
            DocumentReference docRef = _firestoreDb.Collection(collectionName).
                Document(document?.GetType()?.GetProperty("Id")?.GetValue(document)?.ToString());
            return await docRef.SetAsync(document, SetOptions.MergeAll);
        }

        /// <summary>
        /// Method that are needed to update specifique document fields into firestore database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <param name="documentId"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public async Task<WriteResult?> UpdateFieldsAsync<T>(string collectionName, string documentId, Dictionary<FieldPath, object> fields)
        {
            DocumentReference docRef = _firestoreDb.Collection(collectionName).Document(documentId);
            return await docRef.UpdateAsync(fields);
        }

        /// <summary>
        /// Method that are needed to completely remove  document into firestore database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        public async Task<WriteResult?> RemoveAsync(string collectionName, string documentId)
        {
            DocumentReference docRef = _firestoreDb.Collection(collectionName).Document(documentId);
            return await docRef.DeleteAsync();
        }

        /// <summary>
        /// Method that are needed to retrieve a specifique  document into firestore database by a given document id 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <param name="documentId"></param>
        /// <returns></returns>
        public async Task<T?> GetByIdAsync<T>(string collectionName, string documentId)
        {
            DocumentReference docRef = _firestoreDb.Collection(collectionName)
                .Document(documentId);
            T? obj = default;
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();
            if (snapshot.Exists && snapshot.GetValue<bool>("Deleted") == false)
            {
                obj = snapshot.ConvertTo<T>();
            }
            return obj;
        }

        /// <summary>
        /// Method that are needed to retrieve  all the documents into firestore database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <returns></returns>
        public async Task<List<T>?> GetAllAsync<T>(string collectionName)
        {
            List<T>? collections = new List<T>();
            Query query = _firestoreDb.Collection(collectionName).WhereEqualTo("Deleted", false);

            QuerySnapshot all = await query.GetSnapshotAsync();
            foreach (DocumentSnapshot document in all.Documents)
            {

                T obj = document.ConvertTo<T>();
                collections?.Add(obj);
            }
            return collections;
        }

        /// <summary>
        /// Method that are needed to retrieve  all the documents into firestore database
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="collectionName"></param>
        /// <returns></returns>
        public async Task<List<T>?> GetByKeywordAsync<T>(string collectionName,
            string propertyName, object keyword, int? pageNumber = null, int? numberPerPage = null)
        {
            List<T>? collections = new List<T>();
            Query query = _firestoreDb.Collection(collectionName)
                .WhereEqualTo("Deleted", false)
                .WhereEqualTo(propertyName, keyword);


            if (pageNumber is not null && numberPerPage is not null)
            {
                query = query
                    .OrderByDescending("CreatedDate")
                    .Limit((int)(pageNumber * numberPerPage));
            }
            try
            {
                QuerySnapshot all = await query.GetSnapshotAsync();
                foreach (DocumentSnapshot document in all.Documents)
                {
                    T obj = document.ConvertTo<T>();
                    collections?.Add(obj);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return collections;
        }
    }
}
