using Microsoft.Win32;
using OfficeOpenXml;
using SataStockManagement.Models.Request;
using SataStockManagement.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SataStockManagement.Views
{
    public partial class DeliveryOrdersView : UserControl
    {
        private readonly ApiService _apiService;

        public DeliveryOrdersView()
        {
            InitializeComponent();
            _apiService = new ApiService();
            
            // Set EPPlus license context (required for EPPlus 5.0+)
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        private async void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Open file dialog to select Excel file
                var openFileDialog = new OpenFileDialog
                {
                    Title = "Chọn file Excel để import",
                    Filter = "Excel Files|*.xlsx;*.xls",
                    FilterIndex = 1
                };

                if (openFileDialog.ShowDialog() != true)
                    return;

                // Read Excel file
                var importItems = ReadExcelFile(openFileDialog.FileName);

                if (importItems == null || importItems.Count == 0)
                {
                    MessageBox.Show(
                        "File Excel không có dữ liệu hoặc định dạng không đúng!",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                    return;
                }

                // Show confirmation
                var result = MessageBox.Show(
                    $"Bạn có muốn import {importItems.Count} đơn giao hàng không?",
                    "Xác nhận Import",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                if (result != MessageBoxResult.Yes)
                    return;

                // Send to API
                var response = await _apiService.BulkImportDeliveryOrdersAsync(importItems);

                if (response.Success)
                {
                    MessageBox.Show(
                        response.Message,
                        "Thành công",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );

                    // Refresh the delivery orders list
                    if (DataContext is ViewModels.DashboardViewModel viewModel)
                    {
                        await viewModel.RefreshDeliveryOrdersAsync();
                    }
                }
                else
                {
                    var errorMessage = response.Message;
                    if (response.Errors != null && response.Errors.Any())
                    {
                        errorMessage += "\n\nChi tiết lỗi:\n" + string.Join("\n", response.Errors);
                    }

                    MessageBox.Show(
                        errorMessage,
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khi import: {ex.Message}",
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
        }

        private List<DeliveryOrderImportItem> ReadExcelFile(string filePath)
        {
            var importItems = new List<DeliveryOrderImportItem>();

            try
            {
                using (var package = new ExcelPackage(new FileInfo(filePath)))
                {
                    var worksheet = package.Workbook.Worksheets[0]; // Get first worksheet
                    var rowCount = worksheet.Dimension?.Rows ?? 0;

                    if (rowCount < 2) // No data rows (assuming row 1 is header)
                        return importItems;

                    // Start from row 2 (skip header)
                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            var productCode = worksheet.Cells[row, 1].Value?.ToString()?.Trim();
                            var poNumber = worksheet.Cells[row, 2].Value?.ToString()?.Trim();
                            var deliveryDateValue = worksheet.Cells[row, 3].Value;
                            var quantityValue = worksheet.Cells[row, 4].Value;

                            // Skip empty rows
                            if (string.IsNullOrWhiteSpace(productCode) && 
                                string.IsNullOrWhiteSpace(poNumber) && 
                                deliveryDateValue == null && 
                                quantityValue == null)
                                continue;

                            // Validate required fields
                            if (string.IsNullOrWhiteSpace(productCode) ||
                                string.IsNullOrWhiteSpace(poNumber) ||
                                deliveryDateValue == null ||
                                quantityValue == null)
                            {
                                throw new Exception($"Dòng {row}: Thiếu thông tin bắt buộc");
                            }

                            // Parse delivery date with multiple format support
                            DateTime deliveryDate;
                            if (deliveryDateValue is DateTime dt)
                            {
                                // Already a DateTime object
                                deliveryDate = dt;
                            }
                            else if (deliveryDateValue is double doubleValue)
                            {
                                // Excel stores dates as double (OLE Automation date)
                                try
                                {
                                    deliveryDate = DateTime.FromOADate(doubleValue);
                                }
                                catch
                                {
                                    throw new Exception($"Dòng {row}: Ngày giao hàng không hợp lệ (giá trị số: {doubleValue})");
                                }
                            }
                            else
                            {
                                // Try parsing as string with multiple formats
                                string dateStr = deliveryDateValue.ToString().Trim();
                                
                                // Define supported date formats
                                string[] dateFormats = new[]
                                {
                                    // Vietnamese format (day first)
                                    "dd/MM/yyyy",
                                    "d/M/yyyy",
                                    "dd-MM-yyyy",
                                    "d-M-yyyy",
                                    "dd.MM.yyyy",
                                    "d.M.yyyy",
                                    
                                    // US format (month first)
                                    "MM/dd/yyyy",
                                    "M/d/yyyy",
                                    "MM-dd-yyyy",
                                    "M-d-yyyy",
                                    
                                    // ISO format
                                    "yyyy-MM-dd",
                                    "yyyy/MM/dd",
                                    "yyyy.MM.dd",
                                    
                                    // With time
                                    "dd/MM/yyyy HH:mm:ss",
                                    "dd/MM/yyyy HH:mm",
                                    "MM/dd/yyyy HH:mm:ss",
                                    "MM/dd/yyyy HH:mm",
                                    "yyyy-MM-dd HH:mm:ss",
                                    "yyyy-MM-dd HH:mm",
                                    
                                    // Short formats
                                    "dd/MM/yy",
                                    "d/M/yy",
                                    "MM/dd/yy",
                                    "M/d/yy"
                                };

                                bool parsed = false;
                                
                                // Try exact format parsing first
                                if (DateTime.TryParseExact(dateStr, dateFormats, 
                                    CultureInfo.InvariantCulture, 
                                    DateTimeStyles.None, out deliveryDate))
                                {
                                    parsed = true;
                                }
                                // Try with Vietnamese culture
                                else if (DateTime.TryParseExact(dateStr, dateFormats, 
                                    new CultureInfo("vi-VN"), 
                                    DateTimeStyles.None, out deliveryDate))
                                {
                                    parsed = true;
                                }
                                // Last attempt with general parsing
                                else if (DateTime.TryParse(dateStr, out deliveryDate))
                                {
                                    parsed = true;
                                }
                                
                                if (!parsed)
                                {
                                    throw new Exception($"Dòng {row}: Ngày giao hàng không hợp lệ '{dateStr}'.\n" +
                                        "Định dạng được hỗ trợ: dd/MM/yyyy, MM/dd/yyyy, yyyy-MM-dd");
                                }
                            }

                            // Parse quantity
                            if (!int.TryParse(quantityValue.ToString(), out int quantity) || quantity <= 0)
                            {
                                throw new Exception($"Dòng {row}: Số lượng không hợp lệ");
                            }

                            importItems.Add(new DeliveryOrderImportItem
                            {
                                ProductCode = productCode,
                                PoNumber = poNumber,
                                DeliveryDate = deliveryDate,
                                Quantity = quantity
                            });
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(
                                ex.Message,
                                "Lỗi đọc dữ liệu",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi đọc file Excel: {ex.Message}",
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
                return null;
            }

            return importItems;
        }
    }
    
}
