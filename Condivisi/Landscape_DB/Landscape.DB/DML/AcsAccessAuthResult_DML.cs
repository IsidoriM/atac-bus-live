using System;
using System.Linq;

namespace Landscape.DB.DML
{
    public enum AcsEventType
    {
        ///<summary>Viene restituito quando non è necessario richiamare GetAcsEventType perché l'evento richiesto non è di tipo autorizzativo</summary>
        ERROR_NO_AUTH_EVENT = -1,
        ///<summary>Accesso consentito</summary>
        GRANTED = 1,
        ///<summary>Accesso negato: chiave non assegnata a nessuna persona</summary>
        DENIED_KEY_UNASSIGNED = 2,
        ///<summary>Accesso negato: data precedente all'inizio del periodo di validità della chiave</summary>
        DENIED_KEY_TOO_EARLY = 3,
        ///<summary>Accesso negato: data oltre la fine del periodo di validità della chiave</summary>
        DENIED_KEY_EXPIRED = 4,
        ///<summary>Accesso negato: il flag di attivazione della chiave è spento</summary>
        DENIED_KEY_DISABLED = 5,
        ///<summary>Accesso negato: la chiave è assegnata ad una persona che non è autorizzata ad aprire il varco richiesto o è fuori fascia oraria</summary>
        DENIED_KEY_UNAUTHORIZED = 6,
        ///<summary>Il DeviceID del varco fornito non è stato trovato</summary>
        ERROR_WRONG_DEVICE = 7,
        ///<summary>Il GroupID del varco fornito non è stato trovato</summary>
        ERROR_WRONG_GROUP = 8,
        ///<summary>Accesso consentito e sblocco del varco fino ad una certa data</summary>
        GRANTED_FREEOPEN = 9,
        ///<summary>Accesso consentito in un momento in cui il varco era disconnesso</summary>
        GRANTED_OFFLINE = 10,
        ///<summary>Accesso negato in un momento in cui il varco era disconnesso</summary>
        DENIED_OFFLINE = 11,
        ///<summary>Segnalazione che la chiave è stata dimenticata nel cilindro</summary>
        KEY_LEFT_IN_CYLINDER = 12,
        ///<summary>Accesso negato a seguito di un errore</summary>
        DENIED_ERROR = 13,
        ///<summary>Accesso negato perché fuori fascia oraria</summary>
        DENIED_OUT_OF_TIME_SLOT = 14,
        ///<summary>Accesso negato perché non è stata impostata l'ora nel dispositivo</summary>
        DENIED_TIME_NOT_SET = 15,
        ///<summary>Evento di rimozione della chiave dal cilindro
        KEY_REMOVED = 16,
        ///<summary>Il varco ha consentito l'acceso, ma non avrebbe dovuto. Possibile disallineamento dell'HUB.</summary>
        GRANTED_OUT_OF_SYNC = 17,
        ///<summary>Il varco ha negato l'acceso, ma non avrebbe dovuto. Possibile disallineamento dell'HUB.</summary>
        DENIED_OUT_OF_SYNC = 18,
        ///<summary>Accesso consentito ma è stato utilizzato un codice pin anti-coercizione</summary>
        GRANTED_DURESS_USED = 19,
        ///<summary>Accesso negato: errore PIN</summary>
        DENIED_WRONG_PIN = 20,
        ///<summary>Accesso negato: sequenza PIN non completata</summary>
        DENIED_WRONG_PIN_SEQUENCE = 21,
        ///<summary>Accesso negato: airlock occupato</summary>
        DENIED_AIRLOCK_BUSY = 22,
            ///<summary>Accesso negato: limite occupanti airlock</summary>
        DENIED_AIRLOCK_OCCUPANCY_LIMIT = 23,
    }

    public class AcsAccessAuthResult
    {
        #region attributes
        int         _Result;
        DateTime?   _FreeAccessEnd;

        static AcsEventType[] DeniedEvents = {  AcsEventType.DENIED_KEY_UNASSIGNED,
                                                AcsEventType.DENIED_KEY_TOO_EARLY,
                                                AcsEventType.DENIED_KEY_EXPIRED,
                                                AcsEventType.DENIED_KEY_DISABLED,
                                                AcsEventType.DENIED_KEY_UNAUTHORIZED,
                                                AcsEventType.DENIED_OUT_OF_TIME_SLOT,
                                                AcsEventType.DENIED_TIME_NOT_SET,
                                                AcsEventType.GRANTED_DURESS_USED,
                                                AcsEventType.DENIED_WRONG_PIN,
                                                AcsEventType.DENIED_WRONG_PIN_SEQUENCE,
                                                AcsEventType.DENIED_AIRLOCK_BUSY,
                                                AcsEventType.DENIED_AIRLOCK_OCCUPANCY_LIMIT};

        static AcsEventType[] GrantedEvents = { AcsEventType.GRANTED,
                                                AcsEventType.GRANTED_FREEOPEN};

        #endregion

        #region properties

        public AcsEventType Result
        {
            get { return (AcsEventType)_Result; }
            set { _Result = (int)value; }
        }
        public DateTime? FreeAccessEnd
        {
            get { return _FreeAccessEnd; }
            set { _FreeAccessEnd = value; }
        }

        bool IsGranted(AcsEventType evt)
        {
            return GrantedEvents.Contains(evt);
        }

        bool IsDenied(AcsEventType evt)
        {
            return DeniedEvents.Contains(evt);
        }

        /// <summary>
        /// Da richiamare per avere il codice definitivo da inviare ad AcsAccessAdd, ma solo per gli eventi ONLINE di accesso autorizzato o negato.
        /// Verifica la congruenza dell'azione autorizzativa del varco e restituisce eventuali anomalie.
        /// </summary>
        /// <param name="GateEvent">Evento autorizzativo notificato dal varco</param>
        /// <returns></returns>
        public AcsEventType GetAcsEventType(AcsEventType GateEvent)
        {
            if (IsGranted(GateEvent)) // il varco ha autorizzato l'accesso
            {
                if (IsGranted(Result)) // il varco ha autorizzato e anche l'api
                {
                    if (Result == AcsEventType.GRANTED_FREEOPEN)
                        return AcsEventType.GRANTED_FREEOPEN; // va attivato il free open
                    else
                        return Result; // accesso consentito
                }
                else if (IsDenied(Result)) // il varco ha autorizzato l'accesso ma l'api NO
                {
                    return AcsEventType.GRANTED_OUT_OF_SYNC; // segnalo l'anomalia
                }
                else // la risposta dell'api non è un evento autorizzativo (es. errore)
                {
                    return Result;
                }
            }
            else if (IsDenied(GateEvent)) // il varco ha negato l'accesso
            {
                if (IsDenied(Result)) // il varco ha negato e anche l'api
                {
                    if (GateEvent == AcsEventType.DENIED_KEY_UNAUTHORIZED)
                        return Result; // se generico uso il codice dell'evento fornito dall'api
                    else
                        return GateEvent; // eltrimenti utilizzo il dettaglio fornito dal varco
                }
                else if (IsGranted(Result)) // il varco ha negato l'accesso ma l'api ha consentito
                {
                    return AcsEventType.DENIED_OUT_OF_SYNC; // segnalo l'anomalia
                }
                else // la risposta dell'api non è un evento autorizzativo (es. errore)
                {
                    return Result;
                }
            }
            else // l'evento che è stato richiesto di inserire non è autorizzativo
            {
                return AcsEventType.ERROR_NO_AUTH_EVENT; // quindi non serviva chiamare questa funzione
            }
        }

        #endregion
    }
}
