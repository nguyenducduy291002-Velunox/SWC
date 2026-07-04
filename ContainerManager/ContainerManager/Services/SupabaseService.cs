using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ContainerManager.Models;

namespace ContainerManager.Services
{
    /// <summary>
    /// Gọi REST API của Supabase (PostgREST) để đọc/ghi/sửa/xóa dữ liệu container.
    /// Nhiều người, nhiều máy dùng chung sẽ thấy cùng một dữ liệu vì mọi thứ nằm trên cloud.
    /// </summary>
    public class SupabaseService
    {
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public SupabaseService()
        {
            if (AppConfig.SupabaseUrl.Contains("DÁN_") || AppConfig.SupabaseAnonKey.Contains("DÁN_"))
            {
                throw new InvalidOperationException(
                    "Chưa cấu hình Supabase. Mở file AppConfig.cs và dán SupabaseUrl + SupabaseAnonKey " +
                    "theo hướng dẫn trong README.md trước khi chạy ứng dụng.");
            }

            _http = new HttpClient
            {
                BaseAddress = new Uri($"{AppConfig.SupabaseUrl.TrimEnd('/')}/rest/v1/{AppConfig.TableName}")
            };
            _http.DefaultRequestHeaders.Add("apikey", AppConfig.SupabaseAnonKey);
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppConfig.SupabaseAnonKey);
            _http.Timeout = TimeSpan.FromSeconds(20);
        }

        public async Task<List<ContainerRecord>> GetAllAsync(string? searchTerm = null)
        {
            string query = "?select=*&order=id.desc";

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = Uri.EscapeDataString(searchTerm.Trim());
                query +=
                    $"&or=(so_container.ilike.*{term}*," +
                    $"so_seal.ilike.*{term}*," +
                    $"so_to_khai.ilike.*{term}*," +
                    $"so_tk_vcdl.ilike.*{term}*," +
                    $"so_booking.ilike.*{term}*," +
                    $"ma_tau.ilike.*{term}*," +
                    $"ma_sa_lan.ilike.*{term}*," +
                    $"chu_hang.ilike.*{term}*," +
                    $"ghi_chu.ilike.*{term}*)";
            }

            var response = await _http.GetAsync(query);
            await EnsureSuccess(response, "tải dữ liệu");

            var records = await response.Content.ReadFromJsonAsync<List<ContainerRecord>>(_jsonOptions);
            return records ?? new List<ContainerRecord>();
        }

        public async Task<ContainerRecord> InsertAsync(ContainerRecord record)
        {
            record.NgayCapNhat = DateTime.UtcNow;
            record.NguoiCapNhat = Environment.UserName;

            var content = JsonContent.Create(record, options: _jsonOptions);
            var request = new HttpRequestMessage(HttpMethod.Post, "")
            {
                Content = content
            };
            request.Headers.Add("Prefer", "return=representation");

            var response = await _http.SendAsync(request);
            await EnsureSuccess(response, "thêm dòng mới");

            var created = await response.Content.ReadFromJsonAsync<List<ContainerRecord>>(_jsonOptions);
            return created is { Count: > 0 } ? created[0] : record;
        }

        public async Task UpdateAsync(ContainerRecord record)
        {
            record.NgayCapNhat = DateTime.UtcNow;
            record.NguoiCapNhat = Environment.UserName;

            var content = JsonContent.Create(record, options: _jsonOptions);
            var request = new HttpRequestMessage(HttpMethod.Patch, $"?id=eq.{record.Id}")
            {
                Content = content
            };

            var response = await _http.SendAsync(request);
            await EnsureSuccess(response, "cập nhật dữ liệu");
        }

        public async Task DeleteAsync(long id)
        {
            var response = await _http.DeleteAsync($"?id=eq.{id}");
            await EnsureSuccess(response, "xóa dữ liệu");
        }

        private static async Task EnsureSuccess(HttpResponseMessage response, string action)
        {
            if (!response.IsSuccessStatusCode)
            {
                string body = await response.Content.ReadAsStringAsync();
                throw new InvalidOperationException(
                    $"Không thể {action} (mã lỗi {(int)response.StatusCode}). " +
                    $"Kiểm tra kết nối Internet và cấu hình Supabase.\n\nChi tiết: {body}");
            }
        }
    }
}
