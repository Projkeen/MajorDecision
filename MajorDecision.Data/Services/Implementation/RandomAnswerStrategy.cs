using MajorDecision.Data.Services.Abstract;
using MajorDecision.Web.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajorDecision.Data.Services.Implementation
{
    public class RandomAnswerStrategy : IAnswerStrategy
    {
        public string Type
        {
            get { return "random"; }
            set { Type = value; }
        }

        public Task<string> GetAnswerAsync(string request, ApplicationUser applicationUser)
        {
            int secretNumber = DateTime.Now.Second * request.Length;
            Random random = new Random();
            int rnd = random.Next(100);
            string ans = null;
            //decision.Answer = str.Length.ToString();                   
            //int ans = int.Parse(decision.Question.Length.ToString());           
            if (secretNumber % 2 == 0 && rnd % 2 == 0)
            {
                return Task.FromResult(ans = "yes");
            }
            else if (secretNumber % 2 != 0 && rnd % 2 != 0)
            {
                return Task.FromResult(ans = "yes");
            }
            else
            {
                return Task.FromResult(ans = "no");
            }
        }
    }
}
