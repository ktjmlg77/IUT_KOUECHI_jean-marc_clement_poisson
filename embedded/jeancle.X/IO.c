/*
 * File:   IO.c
 */

#include <xc.h>
#include "IO.h"

void InitIO()
{
    //****************************************************************************************************/
    // Declaration des pin Analogiques
    //****************************************************************************************************/
    ANSELA=0;             //Desactivation de toutes entree analogique
    ANSELB=0;             //Desactivation de toutes entree analogique
    ANSELD=0;             //Desactivation de toutes entree analogique
    ANSELC=0;             //Desactivation de toutes entree analogique
    ANSELE=0;             //Desactivation de toutes entree analogique
    ANSELG=0;             //Desactivation de toutes entree analogique

    // Configuration des sorties

    //******* LED ***************************
    _TRISJ6 = 0;  // LED Orange
    _TRISJ5 = 0; //LED Blanche
    _TRISA0 = 0; //LED Blanche 2
    _TRISJ4 = 0; // LED Bleue
    _TRISA9 = 0; // LED Bleue 2
    _TRISJ11 = 0; // LED Rouge
    _TRISH10 = 0; // LED Verte 
    
    _TRISJ10 = 0; //PWM Enable
    
    
    
    //****** Moteurs ************************

    // Configuration des entrées
    _TRISH0 = 1;
    _TRISH2 = 1;

    /****************************************************************************************************/
    // Gestion des pin remappables
    /****************************************************************************************************/
    UnlockIO(); // On unlock les registres d'entrées/sorties, ainsi que les registres des PPS
    
    _U1RXR1 = 78; //Remappe la RP... sur l?éentre Rx1
    _RP79R = 0b00001; //Remappe la sortie Tx1 vers RP...

    
    //Assignation des remappable pins
        
    LockIO(); // On lock les registres d'entrées/sorties, ainsi que les registres des PPS
}


void LockIO() {
    asm volatile ("mov #OSCCON,w1 \n"
                "mov #0x46, w2 \n"
                "mov #0x57, w3 \n"
                "mov.b w2,[w1] \n"
                "mov.b w3,[w1] \n"
                "bset OSCCON, #6":: : "w1", "w2", "w3");
}

void UnlockIO() {
    asm volatile ("mov #OSCCON,w1 \n"
                "mov #0x46, w2 \n"
                "mov #0x57, w3 \n"
                "mov.b w2,[w1] \n"
                "mov.b w3,[w1] \n"
                "bclr OSCCON, #6":: : "w1", "w2", "w3");
}