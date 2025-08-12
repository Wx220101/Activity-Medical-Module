using Microsoft.AspNetCore.Mvc;
using Dapper;
using System.Collections.Generic;
using System.Linq;
using System.Data;

// 确保命名空间与你项目一致
namespace 智慧养老院系统.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityController : ControllerBase
    {
        private readonly OracleDb _oracleDb;

        public ActivityController(OracleDb oracleDb)
        {
            _oracleDb = oracleDb;
        }

        // GET: api/Activity
        [HttpGet]
        public IActionResult GetAllActivities()
        {
            try
            {
                using IDbConnection db = _oracleDb.CreateConnection();
                var result = db.Query<Activity>("SELECT * FROM SYS.ACTIVITYSCHEDULE").ToList();
                return Ok(result);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"查询失败: {ex.Message}");
            }
        }

        // POST: api/Activity
        [HttpPost]
        public IActionResult CreateActivity([FromBody] Activity activity)
        {
            try
            {
                using IDbConnection db = _oracleDb.CreateConnection();
                var sql = @"INSERT INTO SYS.ACTIVITYSCHEDULE (ACTIVITYID, ACTIVITYNAME, LOCATION, STARTTIME, STAFFID)
                            VALUES (:ActivityId, :ActivityName, :Location, :StartTime, :StaffId)";
                var rows = db.Execute(sql, activity);
                return Ok(new { inserted = rows });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, $"插入失败: {ex.Message}");
            }
        }
    }

    // DTO / Model 类
    public class Activity
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public string Location { get; set; }
        public System.DateTime StartTime { get; set; }
        public int StaffId { get; set; }
    }
}
