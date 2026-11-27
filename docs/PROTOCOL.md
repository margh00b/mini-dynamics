# Protocol
## Telemetry (UDP, simulator to API, port 9100)
One text packet per cabinet per sample:
T|<id>|<angle>|<temp>|<seq>
Example: T|cab1|3.2|41.5|1087
seq increases by 1 per packet per cabinet, so the receiver can spot lost 
packets.
## Control (TCP, API to simulator, port 9200)
Request (one line): SET <id> <angle>
Reply (one line): OK, or ERR <reason>
Reasons: bad_command, unknown_id, bad_angle
Angle rules: 0.0 to 10.0, in steps of 0.1.
## Cabinets
cab1, cab2, cab3