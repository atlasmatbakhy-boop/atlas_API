using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using atlas_API.Data;
using atlas_API.DTOs;

namespace atlas_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VideosController : ControllerBase
    {
        private readonly AtlasDbContext _context;

        public VideosController(AtlasDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetVideos(
    int page = 1,
    int pageSize = 10)


        {

            var videos = await _context.Videos
    .OrderBy(v => v.vl_number)
    .Skip((page - 1) * pageSize)
    .Take(pageSize)
    .Select(v => new VideoLibraryListDto
    {
        vl_id = v.vl_id,
        vl_number = v.vl_number,
        vl_name = v.vl_name,
        vl_chef = v.vl_chef,
        vl_status = v.vl_status,
        vl_ready_to_post = v.vl_ready_to_post,
        vl_image_done = v.vl_image_done,
        vl_voice_done = v.vl_voice_done,
        vl_montage_done = v.vl_montage_done,
        vl_code_done = v.vl_code_done,

        vl_type_view = v.vl_type_view,
        vl_duration = v.vl_duration,

        vl_yout_post_flag = v.vl_yout_post_flag,
        vl_face_post_flag = v.vl_face_post_flag,
        vl_inst_post_flag = v.vl_inst_post_flag,
        vl_tikt_post_flag = v.vl_tikt_post_flag,
        vl_twit_post_flag = v.vl_twit_post_flag,
        vl_tele_post_flag = v.vl_tele_post_flag,
        vl_pint_post_flag = v.vl_pint_post_flag,
        vl_redd_post_flag = v.vl_redd_post_flag,
        vl_kwai_post_flag = v.vl_kwai_post_flag,
        vl_like_post_flag = v.vl_like_post_flag,
        vl_snap_post_flag = v.vl_snap_post_flag,
        vl_webs_post_flag = v.vl_webs_post_flag,
        vl_andr_post_flag = v.vl_andr_post_flag,
        vl_ios_post_flag = v.vl_ios_post_flag,

        vl_cloudflare_video_id = v.vl_cloudflare_video_id,
        vl_cloudflare_image_id = v.vl_cloudflare_image_id,
        vl_last_sync = v.vl_last_sync,
    })
    .ToListAsync();

            return Ok(videos);

        }
    }
}