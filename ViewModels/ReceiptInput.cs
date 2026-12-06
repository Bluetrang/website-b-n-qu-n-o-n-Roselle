using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public record ReceiptInput(int Supplier,int Product,int Qty,decimal Cost);
