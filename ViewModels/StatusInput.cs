using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public record StatusInput(string Status,string? Carrier,string? Tracking);
