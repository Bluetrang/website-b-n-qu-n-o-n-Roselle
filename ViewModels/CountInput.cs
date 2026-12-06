using System.ComponentModel.DataAnnotations;
using QuanLyBanQuanAo.Models;
namespace QuanLyBanQuanAo.ViewModels;
public record CountInput(int Product,int Actual,int Expected,string Note);
