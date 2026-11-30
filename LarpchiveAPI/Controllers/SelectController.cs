using Larpchive_Of_Our_Own;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using ViewModel;
namespace LarpchiveAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SelectController : Controller
    {
        [HttpGet]
        public Users LoginAttempt(string username, string passwordHashBase64)
        {
            UsersDB db = new UsersDB();

            Users u = db.SelectAll().FirstOrDefault(x => (x.Username == username && x.Password == passwordHashBase64));
            return u;
        }

        #region                       =-=-=-=-=-=Get=-=-=-=-=-=
        [HttpGet]
        public TagList SelectAllTags()
        {
            TagsDB db = new TagsDB();
            TagList Tags = db.SelectAll();
            return Tags;
        }
        [HttpGet]
        public AgeRatingList SelectAllAgeRatings()
        {
            AgeRatingDB db = new AgeRatingDB();
            AgeRatingList AgeRating = db.SelectAll();
            return AgeRating;
        }
        [HttpGet]
        public PrivacyList SelectAllPrivacy()
        {
            PrivacyDB db = new PrivacyDB();
            PrivacyList Privacy = db.SelectAll();
            return Privacy;
        }
        [HttpGet]
        public LanguageList SelectAllLanguages()
        {
            LanguagesDB db = new LanguagesDB();
            LanguageList Languages = db.SelectAll();
            return Languages;
        }
        [HttpGet]
        public ChapterList SelectAllChapters()
        {
            ChaptersDB db = new ChaptersDB();
            ChapterList Chapters = db.SelectAll();
            return Chapters;
        }
        [HttpGet]
        public CommentList SelectAllComments()
        {
            CommentsDB db = new CommentsDB();
            CommentList Comments = db.SelectAll();
            return Comments;
        }
        [HttpGet]
        public UserList SelectAllUsers()
        {
            UsersDB db = new UsersDB();
            UserList Users = db.SelectAll();
            return Users;
        }
        [HttpGet]
        public WorksList SelectAllWorks()
        {
            WorksDB db = new WorksDB();
            WorksList Works = db.SelectAll();
            return Works;
        }
        [HttpGet]
        public Tags_On_WorksList SelectAllTags_On_Works()
        {
            Tags_On_WorksDB db = new Tags_On_WorksDB();
            Tags_On_WorksList Tags_On_Works = db.SelectAll();
            return Tags_On_Works;
        }
        [HttpGet]
        public AdminList SelectAllAdmin()
        {
            AdminDB db = new AdminDB();
            AdminList Admin = db.SelectAll();
            return Admin;
        }
        #endregion
        #region                      =-=-=-=-=-=Post=-=-=-=-=-=
        [HttpPost]
        public int InsertTag([FromBody] Tags tags)
        {
            TagsDB db = new TagsDB();
            db.Insert(tags);
            int x = db.SaveChanges();
            return x;
        }
        [HttpPost]
        public int InsertAgeRating([FromBody] AgeRating ageRating)
        {
            AgeRatingDB db = new AgeRatingDB();
            db.Insert(ageRating);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertPrivacy([FromBody] Privacy privacy)
        {
            PrivacyDB db = new PrivacyDB();
            db.Insert(privacy);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertLanguage([FromBody] Languages language)
        {
            LanguagesDB db = new LanguagesDB();
            db.Insert(language);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertChapter([FromBody] Chapters chapter)
        {
            ChaptersDB db = new ChaptersDB();
            db.Insert(chapter);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertComment([FromBody] Comments comment)
        {
            CommentsDB db = new CommentsDB();
            db.Insert(comment);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertUser([FromBody] Users user)
        {
            UsersDB db = new UsersDB();
            db.Insert(user);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertWork([FromBody] Works work)
        {
            WorksDB db = new WorksDB();
            db.Insert(work);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertTag_On_Work([FromBody] Tags_On_Works tagOnWork)
        {
            Tags_On_WorksDB db = new Tags_On_WorksDB();
            db.Insert(tagOnWork);
            int x = db.SaveChanges();
            return x;
        }

        [HttpPost]
        public int InsertAdmin([FromBody] Admin admin)
        {
            AdminDB db = new AdminDB();
            db.Insert(admin);
            int x = db.SaveChanges();
            return x;
        }
        #endregion
        #region                       =-=-=-=-=-=Put=-=-=-=-=-=
        [HttpPut]
        public int UpdateTags([FromBody] Tags x)
        {
            TagsDB db = new TagsDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }
        [HttpPut]
        public int UpdateAgeRating([FromBody] AgeRating x)
        {
            AgeRatingDB db = new AgeRatingDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdatePrivacy([FromBody] Privacy x)
        {
            PrivacyDB db = new PrivacyDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateLanguage([FromBody] Languages x)
        {
            LanguagesDB db = new LanguagesDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateChapter([FromBody] Chapters x)
        {
            ChaptersDB db = new ChaptersDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateComment([FromBody] Comments x)
        {
            CommentsDB db = new CommentsDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateUser([FromBody] Users x)
        {
            UsersDB db = new UsersDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateWork([FromBody] Works x)
        {
            WorksDB db = new WorksDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateTags_On_Work([FromBody] Tags_On_Works x)
        {
            Tags_On_WorksDB db = new Tags_On_WorksDB();
            db.Update(x);
            int y = db.SaveChanges();
            return y;
        }

        [HttpPut]
        public int UpdateAdmin([FromBody] Admin x)
        {
            AdminDB db = new AdminDB();

            Admin existingAdmin = db.SelectAll()
                .FirstOrDefault(a => a.Id == x.Id);

            if (existingAdmin == null)
                return 0;

            existingAdmin.Username = x.Username;
            existingAdmin.Email = x.Email;
            existingAdmin.DateOfCreation = x.DateOfCreation;
            existingAdmin.IsVerified = x.IsVerified;

            db.Update(existingAdmin);

            int y = db.SaveChanges();
            return y;
        }
        #endregion
        #region                       =-=-=-=-=-=Delete=-=-=-=-=-=
        [HttpDelete("{x}")]
        public int DeleteTag(int x)
        {
            TagsDB db = new TagsDB();
            db.Delete(new Tags { Id = x });
            int y = db.SaveChanges();
            return y;
        }
        [HttpDelete("{x}")]
        public int DeleteAgeRating(int x)
        {
            AgeRatingDB db = new AgeRatingDB();
            db.Delete(new AgeRating { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeletePrivacy(int x)
        {
            PrivacyDB db = new PrivacyDB();
            db.Delete(new Privacy { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteLanguage(int x)
        {
            LanguagesDB db = new LanguagesDB();
            db.Delete(new Languages { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteChapter(int x)
        {
            ChaptersDB db = new ChaptersDB();
            db.Delete(new Chapters { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteComment(int x)
        {
            CommentsDB db = new CommentsDB();
            db.Delete(new Comments { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteUser(int x)
        {
            UsersDB db = new UsersDB();
            db.Delete(new Users { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteWork(int x)
        {
            WorksDB db = new WorksDB();
            db.Delete(new Works { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteTags_On_Works(int x)
        {
            Tags_On_WorksDB db = new Tags_On_WorksDB();
            db.Delete(new Tags_On_Works { Id = x });
            int y = db.SaveChanges();
            return y;
        }

        [HttpDelete("{x}")]
        public int DeleteAdmin(int x)
        {
            AdminDB db = new AdminDB();
            db.Delete(new Admin { Id = x });
            int y = db.SaveChanges();
            return y;
        }
        #endregion
    }
}
