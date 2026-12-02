using CI.Server.Plugins.UD.JYDZ.DTO;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 压板程序固定参数。数据来自《CA-WI-ME-009 压合压机作业指导书》G0 的 6.4。
    /// 温度取热板温度，压力取压力设定，时间取压板时间。冷压全程序共用 6.4.6：压力 100psi、时间 60min，指导书没有冷压温度。
    /// </summary>
    public static class FaPressPrograms
    {
        /// <summary>冷压压力，单位 psi。</summary>
        private const string CoolPressure = "100";

        /// <summary>冷压时间，单位 min。</summary>
        private const string CoolTime = "60";

        /// <summary>六套程序。主键只给下拉使用，不对应数据库。</summary>
        public static readonly IReadOnlyList<FaPressProgramDto> All = new[]
        {
            Create(1, "TG150-1", "普通TG及TG150，外层PP不少于2张的四层板，或六层夹层PP不少于4张",
                new[] { 140, 150, 165, 175, 185, 185, 200, 215, 215, 215, 200, 180, 165, 155, 135 },
                new[] { 80, 150, 200, 300, 360, 360, 360, 360, 360, 360, 360, 360, 360, 360, 140 },
                new[] { 3, 5, 5, 10, 8, 8, 15, 5, 36, 13, 7, 5, 5, 5, 12 }),
            Create(2, "TG150-2", "普通TG及TG150，四层外层单张PP，或六层及以上外层单张且夹层不超过3张",
                new[] { 140, 155, 175, 185, 185, 185, 205, 215, 215, 215, 200, 180, 165, 155, 135 },
                new[] { 80, 150, 250, 330, 450, 450, 450, 450, 450, 450, 450, 450, 450, 450, 140 },
                new[] { 3, 5, 4, 5, 5, 13, 15, 4, 39, 15, 5, 5, 5, 5, 12 }),
            Create(3, "TG170-1", "TG170，外层PP不少于2张的四层板，或六层夹层PP不少于4张",
                new[] { 140, 150, 165, 175, 185, 185, 200, 215, 215, 215, 200, 180, 165, 150, 125 },
                new[] { 80, 150, 200, 300, 360, 360, 360, 360, 360, 360, 360, 360, 360, 360, 140 },
                new[] { 3, 5, 5, 10, 8, 8, 11, 5, 36, 35, 19, 6, 6, 6, 13 }),
            Create(4, "TG170-2", "TG170，四层外层单张PP，或六层及以上外层单张且夹层不超过3张",
                new[] { 140, 155, 175, 185, 185, 185, 205, 215, 215, 215, 200, 180, 165, 150, 125 },
                new[] { 80, 150, 250, 330, 450, 450, 450, 450, 450, 450, 450, 450, 450, 450, 140 },
                new[] { 3, 5, 4, 5, 5, 13, 12, 4, 39, 38, 18, 5, 6, 6, 13 }),
            Create(5, "EM370", "EM370材料专用",
                new[] { 140, 155, 180, 180, 200, 200, 220, 220, 210, 210, 200, 200, 140, 0, 0 },
                new[] { 100, 100, 100, 100, 450, 450, 450, 450, 450, 200, 200, 0, 0, 0, 0 },
                new[] { 2, 3, 3, 2, 4, 8, 5, 80, 30, 20, 23, 0, 0, 0, 0 }),
            Create(6, "DZ-M6", "M6材料专用",
                new[] { 140, 180, 235, 235, 210, 210, 160, 160, 100, 100, 0, 0, 0, 0, 0 },
                new[] { 100, 250, 450, 450, 450, 450, 450, 200, 200, 200, 0, 0, 0, 0, 0 },
                new[] { 8, 6, 6, 3, 17, 70, 80, 10, 15, 20, 0, 0, 0, 0, 0 })
        };

        /// <summary>
        /// 按主键取一套程序。返回副本，避免调用方改到固定数据。
        /// </summary>
        /// <param name="id">程序主键，1 到 6</param>
        /// <returns>程序和 15 段加冷压。没有时返回 null</returns>
        public static FaPressProgramDto? Find(long id)
        {
            var source = All.FirstOrDefault(x => x.CID == id);
            return source == null ? null : Copy(source);
        }

        /// <summary>组装一套程序。三段数组都是 15 个步骤，顺序与指导书 STEP 1 到 15 一致。</summary>
        private static FaPressProgramDto Create(long id, string no, string name, int[] temp, int[] pressure, int[] time)
        {
            var program = new FaPressProgramDto { CID = id, CPROGRAM_NO = no, CPROGRAM_NAME = name };
            for (var step = 1; step <= 15; step++)
            {
                program.Params.Add(new FaPressParamDto
                {
                    CPARAM_TYPE = "压板",
                    CSTEP_NO = step,
                    CTEMP = temp[step - 1].ToString(),
                    CPRESSURE = pressure[step - 1].ToString(),
                    CTIME = time[step - 1].ToString()
                });
            }
            program.Params.Add(new FaPressParamDto
            {
                CPARAM_TYPE = "冷压",
                CSTEP_NO = 0,
                CTEMP = "",
                CPRESSURE = CoolPressure,
                CTIME = CoolTime
            });
            return program;
        }

        /// <summary>复制程序和步骤，供接口返回。</summary>
        private static FaPressProgramDto Copy(FaPressProgramDto source)
        {
            return new FaPressProgramDto
            {
                CID = source.CID,
                CPROGRAM_NO = source.CPROGRAM_NO,
                CPROGRAM_NAME = source.CPROGRAM_NAME,
                Params = source.Params.Select(x => new FaPressParamDto
                {
                    CPARAM_TYPE = x.CPARAM_TYPE,
                    CSTEP_NO = x.CSTEP_NO,
                    CTEMP = x.CTEMP,
                    CPRESSURE = x.CPRESSURE,
                    CTIME = x.CTIME
                }).ToList()
            };
        }
    }
}
