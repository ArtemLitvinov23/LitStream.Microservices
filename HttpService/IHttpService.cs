
namespace HttpService
{
    public interface IHttpService
    { 
        Task<T> Get<T>(string uri, string savedToken);
        Task<List<T>> GetAll<T>(string uri, string savedToken);
        Task Post(string uri, object value, string savedToken);
        Task<T> Post<T>(string uri, object value, string savedToken);
        Task Put(string uri, object value, string savedToken);
        Task<T> Put<T>(string uri, object value, string savedToken);
        Task Patch(string uri, object value, string savedToken);
        Task Delete(string uri, string savedToken);
    }
}
