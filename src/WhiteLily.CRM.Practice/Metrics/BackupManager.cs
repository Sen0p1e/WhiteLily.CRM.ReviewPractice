using System;
namespace WhiteLily.CRM.Metrics
{
    // ПЗ №4, Вариант 14: BackupManager.RunIncremental()
    public class BackupManager
    {
        public string RunIncremental(string target, long freeSpaceMb, long dbSizeMb, bool compress, bool encrypt, bool verify)
        {
            if (string.IsNullOrEmpty(target)) return "ERR_TARGET";
            long needed = compress ? dbSizeMb / 2 : dbSizeMb;
            if (freeSpaceMb < needed) return "ERR_NO_SPACE";
            if (target == "Cloud" && !encrypt) return "ERR_ENCRYPT_REQUIRED";
            if (target == "Local" && dbSizeMb > 50000 && !compress) return "WARN_COMPRESS";
            if (verify && encrypt) return "OK_VERIFIED_ENC";
            if (verify) return "OK_VERIFIED";
            return "OK";
        }
    }
}
