using Microsoft.AspNetCore.Http;
using Photonic.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Photonic.Services.DTOs.PhotoShoot
{
    public class AddFilesToPhotoShootDTO
    {
        public Guid PhotoShootId { get; set; }
        public string? PersonFullName { get; set; }
        public List<IFormFile>? FormFiles { get; set; }
    }
}
