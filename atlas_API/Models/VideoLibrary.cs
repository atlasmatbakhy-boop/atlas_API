using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace atlas_API.Models
{
    [Table("video_library_main")]
    public class VideoLibrary
    {
        [Key]
        public int vl_id { get; set; }

        public int? vl_number { get; set; }

        public bool? vl_status { get; set; }

        public bool? vl_ready_to_post { get; set; }

        public bool? vl_image_done { get; set; }

        public bool? vl_voice_done { get; set; }

        public bool? vl_montage_done { get; set; }

        public bool? vl_code_done { get; set; }

        public string? vl_name { get; set; }

        public string? vl_chef { get; set; }

        public string? vl_description { get; set; }

        public bool? vl_type_view { get; set; }
        public int? vl_duration { get; set; }

        public bool? vl_yout_post_flag { get; set; }

        public bool? vl_face_post_flag { get; set; }

        public bool? vl_inst_post_flag { get; set; }

        public bool? vl_tikt_post_flag { get; set; }

        public bool? vl_twit_post_flag { get; set; }

        public bool? vl_tele_post_flag { get; set; }

        public bool? vl_pint_post_flag { get; set; }

        public bool? vl_redd_post_flag { get; set; }

        public bool? vl_kwai_post_flag { get; set; }

        public bool? vl_like_post_flag { get; set; }

        public bool? vl_snap_post_flag { get; set; }

        public bool? vl_webs_post_flag { get; set; }

        public bool? vl_andr_post_flag { get; set; }

        public bool? vl_ios_post_flag { get; set; }

        public DateTime? vl_last_sync { get; set; }

        public string? vl_cloudflare_video_id { get; set; }

        public string? vl_cloudflare_image_id { get; set; }
    }
}