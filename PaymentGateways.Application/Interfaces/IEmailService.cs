using PaymentGateways.Application.DTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentGateways.Application.Interfaces
{
    public interface IEmailService
    {
        Task<bool> Send(string toEmail, string ccEmail, string subject, string body, string cnic, string ip, List<IFormFile>? attachments = null);
    }
}
