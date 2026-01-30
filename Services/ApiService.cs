using Newtonsoft.Json;
using SataStockManagement.Models;
using SataStockManagement.Models.Request;
using SataStockManagement.Views;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

public class ApiService
{
    private const string BaseUrl = "https://app-sato-vietnam-001.azurewebsites.net/api/";
    private readonly HttpClient _httpClient = new HttpClient();

    // ========== CORE HANDLERS ==========

    private async Task<T> GetAsync<T>(string endpoint, string errorMessage)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{BaseUrl}/{endpoint}");

            if (!response.IsSuccessStatusCode)
                return CreateFailResponse<T>(errorMessage);

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (Exception ex)
        {
            return CreateFailResponse<T>($"Lỗi kết nối: {ex.Message}");
        }
    }

    private async Task<T> PostAsync<T>(string endpoint, object data, string errorMessage)
    {
        try
        {
            var content = CreateJsonContent(data);
            var response = await _httpClient.PostAsync($"{BaseUrl}/{endpoint}", content);

            if (!response.IsSuccessStatusCode)
                return CreateFailResponse<T>(errorMessage);

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (Exception ex)
        {
            return CreateFailResponse<T>($"Lỗi kết nối: {ex.Message}");
        }
    }

    private async Task<T> PutAsync<T>(string endpoint, object data, string errorMessage)
    {
        try
        {
            var content = CreateJsonContent(data);
            var response = await _httpClient.PutAsync($"{BaseUrl}/{endpoint}", content);

            if (!response.IsSuccessStatusCode)
                return CreateFailResponse<T>(errorMessage);

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (Exception ex)
        {
            return CreateFailResponse<T>($"Lỗi kết nối: {ex.Message}");
        }
    }

    private async Task<T> DeleteAsync<T>(string endpoint, string errorMessage)
    {
        try
        {
            var response = await _httpClient.DeleteAsync($"{BaseUrl}/{endpoint}");

            if (!response.IsSuccessStatusCode)
                return CreateFailResponse<T>(errorMessage);

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }
        catch (Exception ex)
        {
            return CreateFailResponse<T>($"Lỗi kết nối: {ex.Message}");
        }
    }

    private StringContent CreateJsonContent(object data)
        => new StringContent(JsonConvert.SerializeObject(data), Encoding.UTF8, "application/json");

    private T CreateFailResponse<T>(string message)
    {
        var response = Activator.CreateInstance<T>();
        typeof(T).GetProperty("Success")?.SetValue(response, false);
        typeof(T).GetProperty("Message")?.SetValue(response, message);
        return response;
    }

    // ========== API METHODS ==========

    public Task<LoginResponse> LoginAsync(string username, string password)
        => PostAsync<LoginResponse>(
            "Users/login",
            new LoginRequest { Username = username, Password = password },
            "Đăng nhập thất bại"
        );

    public Task<BaseResponse<List<Stock>>> GetStocksAsync()
        => GetAsync<BaseResponse<List<Stock>>>("Stocks", "Lỗi lấy kho");

    public Task<BaseResponse<List<StockIn>>> GetStockInsAsync()
        => GetAsync<BaseResponse<List<StockIn>>>("StockIns", "Lỗi lấy phiếu nhập");

    public Task<BaseResponse<List<StockOut>>> GetStockOutsAsync()
        => GetAsync<BaseResponse<List<StockOut>>>("StockOuts", "Lỗi lấy phiếu xuất");

    public Task<BaseResponse<List<User>>> GetUsersAsync()
        => GetAsync<BaseResponse<List<User>>>("Users", "Lỗi lấy user");

    public Task<BaseResponse<List<Location>>> GetLocationsAsync()
        => GetAsync<BaseResponse<List<Location>>>("Locations", "Lỗi lấy vị trí");

    public Task<BaseResponse<List<Product>>> GetProductsAsync()
        => GetAsync<BaseResponse<List<Product>>>("Products", "Lỗi lấy sản phẩm");

    public Task<BaseResponse<List<DeliveryOrder>>> GetDeliveryOrdersAsync()
        => GetAsync<BaseResponse<List<DeliveryOrder>>>("DeliveryOrders", "Lỗi lấy phiếu giao hàng");

    public Task<BaseResponse<List<DeliveryOrder>>> BulkImportDeliveryOrdersAsync(List<DeliveryOrderImportItem> items)
        => PostAsync<BaseResponse<List<DeliveryOrder>>>("DeliveryOrders/bulk-import", items, "Import phiếu giao hàng thất bại");

    public Task<BaseResponse<User>> CreateUserAsync(CreateUserRequest request)
        => PostAsync<BaseResponse<User>>("Users", request, "Thêm user thất bại");

    public Task<BaseResponse<User>> UpdateUserAsync(int id, UpdateUserRequest request)
        => PutAsync<BaseResponse<User>>($"Users/{id}", request, "Cập nhật user thất bại");

    public Task<BaseResponse<User>> DeleteUserAsync(int id)
        => DeleteAsync<BaseResponse<User>>($"Users/{id}", "Xóa user thất bại");

    public Task<BaseResponse<Location>> CreateLocationAsync(CreateLocationRequest request)
        => PostAsync<BaseResponse<Location>>("Locations", request, "Thêm vị trí thất bại");

    public Task<BaseResponse<Location>> UpdateLocationAsync(int id, UpdateLocationRequest request)
        => PutAsync<BaseResponse<Location>>($"Locations/{id}", request, "Cập nhật vị trí thất bại");

    public Task<BaseResponse<Location>> DeleteLocationAsync(int id)
        => DeleteAsync<BaseResponse<Location>>($"Locations/{id}", "Xóa vị trí thất bại");

    public Task<BaseResponse<Product>> CreateProductAsync(CreateProductRequest request)
        => PostAsync<BaseResponse<Product>>("Products", request, "Thêm sản phẩm thất bại");

    public Task<BaseResponse<Product>> UpdateProductAsync(int id, UpdateProductRequest request)
        => PutAsync<BaseResponse<Product>>($"Products/{id}", request, "Cập nhật sản phẩm thất bại");

    public Task<BaseResponse<Product>> DeleteProductAsync(int id)
        => DeleteAsync<BaseResponse<Product>>($"Products/{id}", "Xóa sản phẩm thất bại");
}