using MajorDecision.Data.Services.Abstract;
using MajorDecision.Web.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajorDecision.Data.Services.Implementation
{
    public class AnswerFromDbStrategy : IAnswerStrategy
    {
        public string Type
        {
            get { return "answer"; }
            set { Type = value; }
        }
        private readonly ApplicationDbContext _db;
        public AnswerFromDbStrategy(ApplicationDbContext db)
        {
            _db = db;
        }
        public async Task<string> GetAnswerAsync(string request, ApplicationUser applicationUser)
        {
            var randomAnswerFromDb = await _db.Answers.OrderBy(x => Guid.NewGuid()).Select(x => x.Answer).FirstOrDefaultAsync();
            return randomAnswerFromDb;
        }    
    }
}
