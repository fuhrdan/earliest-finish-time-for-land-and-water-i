//*****************************************************************************
//** 3633. Earliest Finish Time for Land and Water Rides I          leetcode **
//*****************************************************************************

int earliestFinishTime(int* landStartTime, int landStartTimeSize, int* landDuration, int landDurationSize, int* waterStartTime, int waterStartTimeSize, int* waterDuration, int waterDurationSize) {
    int retval = 2147483647;

    for (int i = 0; i < landStartTimeSize; i++)
    {
        int landFinish = landStartTime[i] + landDuration[i];

        for (int j = 0; j < waterStartTimeSize; j++)
        {
            int waterFinish = waterStartTime[j] + waterDuration[j];

            /* Land -> Water */
            int finish =
                (landFinish > waterStartTime[j] ? landFinish : waterStartTime[j])
                + waterDuration[j];

            if (finish < retval)
            {
                retval = finish;
            }

            /* Water -> Land */
            finish =
                (waterFinish > landStartTime[i] ? waterFinish : landStartTime[i])
                + landDuration[i];

            if (finish < retval)
            {
                retval = finish;
            }
        }
    }

    return retval;
}