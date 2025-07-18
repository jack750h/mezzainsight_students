using Model.DTOs;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebFrontEnd.Models
{
    public class BatchShortFallsVM
    {
        public BatchInfo Batch { get; set; }
        public List<BatchIngredientDTO> BatchIngredients { get; set; }
    }
}