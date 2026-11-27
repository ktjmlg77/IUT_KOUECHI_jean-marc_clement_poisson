#ifndef TIMER_H
#define TIMER_H
void InitTimer23(void);
void InitTimer1(void);
void InitTimer4(void);
extern volatile unsigned long timestamp;
extern volatile unsigned long timestampFunction;

#endif /* TIMER_H */